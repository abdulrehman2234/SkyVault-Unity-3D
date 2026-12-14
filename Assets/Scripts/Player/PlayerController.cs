using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace StylizedPlatformer
{
    /// <summary>
    /// Responsive third-person platformer controller built on the new Input System.
    /// WASD move, Shift sprint (stamina), Ctrl crouch/slide, Space jump (coyote +
    /// buffer + double jump), Esc/P pause.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(CapsuleCollider))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        public float walkSpeed = 5.4f;
        public float sprintSpeed = 9.2f;
        public float crouchSpeed = 3.4f;
        public float acceleration = 70f;
        public float deceleration = 95f;
        public float airAcceleration = 26f;
        public float rotationSpeed = 16f;

        [Header("Jump")]
        public float jumpHeight = 2.05f;
        public float doubleJumpHeight = 1.75f;
        public float gravity = -32f;
        public float maxFallSpeed = 42f;
        public float coyoteTime = 0.13f;
        public float jumpBufferTime = 0.14f;
        public int extraAirJumps = 1;
        public float jumpCutMultiplier = 0.55f;

        [Header("Crouch / Slide")]
        public float standHeight = 1.8f;
        public float crouchHeight = 1.05f;
        public float slideDuration = 0.58f;
        public float slideBoost = 3.2f;

        [Header("Stamina")]
        public float maxStamina = 100f;
        public float sprintDrain = 24f;
        public float staminaRegen = 19f;
        public float regenDelay = 0.65f;

        [Header("Ground")]
        public LayerMask groundMask;
        public float groundCheckRadius = 0.3f;
        public float groundCheckDistance = 0.62f;

        public bool IsGrounded { get; private set; }
        public bool IsSprinting { get; private set; }
        public bool IsSliding { get; private set; }
        public bool IsCrouching { get; private set; }
        public bool IsAlive { get; private set; } = true;
        public float Stamina { get; private set; }
        public float StaminaNormalized => maxStamina > 0f ? Stamina / maxStamina : 0f;
        public Vector3 Velocity => rb != null ? rb.linearVelocity : Vector3.zero;
        public ThirdPersonCamera CameraRig { get; set; }
        public float CurrentSpeed => rb != null ? new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z).magnitude : 0f;

        Rigidbody rb;
        CapsuleCollider col;
        Animation anim;
        TrailRenderer sprintTrail;
        Transform visual;

        Vector2 moveInput;
        bool sprintHeld;
        bool crouchHeld;
        bool jumpPressed;
        bool jumpHeld;

#if UNITY_EDITOR
        // Editor-only automation hook, used by the build/QA tools to drive the player
        // without relying on OS focus or simulated keyboard input.
        [System.NonSerialized] public bool DebugInputEnabled;
        [System.NonSerialized] public Vector2 DebugMove;
        [System.NonSerialized] public bool DebugSprint;
        [System.NonSerialized] public bool DebugCrouch;
        [System.NonSerialized] public bool DebugJumpHeld;

        public void DebugPressJump() => jumpBufferTimer = jumpBufferTime;
#endif

        float coyoteTimer;
        float jumpBufferTimer;
        float staminaTimer;
        int airJumpsLeft;
        float lastVerticalSpeed;
        float invulnTimer;
        float footstepTimer;
        bool controlLocked;
        bool wasGrounded;
        int animState = -1;
        float defaultHeight;
        Vector3 defaultCenter;

        static readonly string[] StateClips = { "Idle", "Walk", "Run", "Jump", "Fall", "Crouch", "Slide", "Death" };

        void Awake()
        {
            rb = GetComponent<Rigidbody>();
            col = GetComponent<CapsuleCollider>();
            anim = GetComponentInChildren<Animation>(true);

            rb.useGravity = false;
            rb.constraints = RigidbodyConstraints.FreezeRotation;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.linearDamping = 0f;
            rb.angularDamping = 0.05f;

            col.material = new PhysicsMaterial("Player Feet")
            {
                dynamicFriction = 0f,
                staticFriction = 0f,
                frictionCombine = PhysicsMaterialCombine.Minimum,
                bounceCombine = PhysicsMaterialCombine.Minimum
            };

            defaultHeight = col.height;
            defaultCenter = col.center;
            Stamina = maxStamina;

            if (groundMask.value == 0)
            {
                int mask = LayerMask.GetMask("Ground", "Platform");
                groundMask = mask != 0 ? mask : ~0;
            }

            foreach (var t in GetComponentsInChildren<Transform>(true))
            {
                if (t.name == "Sprint Trail")
                {
                    sprintTrail = t.GetComponent<TrailRenderer>();
                    break;
                }
            }
            if (sprintTrail == null)
                sprintTrail = Effects.CreateTrail(transform, new Color(0.45f, 0.9f, 1f));

            visual = transform.childCount > 0 ? transform.GetChild(0) : null;
            if (CameraRig == null) CameraRig = FindFirstObjectByType<ThirdPersonCamera>();
        }

        void Start()
        {
            var gm = GameManager.Instance;
            if (gm != null) gm.RegisterPlayer(this);
        }

        void Update()
        {
            ReadInput();
            if (UIManager.Instance != null && IsAlive)
            {
                if ((Keyboard.current != null &&
                    (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.pKey.wasPressedThisFrame)))
                    UIManager.Instance.TogglePause();
            }

            UpdateCrouchAndStamina(Time.deltaTime);
            UpdateAnimator();
            UpdateEffects(Time.deltaTime);

            if (invulnTimer > 0f) invulnTimer -= Time.deltaTime;

            if (transform.position.y < -24f && IsAlive)
                OnFall();
        }

        void FixedUpdate()
        {
            if (!IsAlive)
            {
                rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
                return;
            }

            bool paused = GameManager.Instance != null && GameManager.Instance.IsPaused;
            if (paused)
            {
                rb.linearVelocity = Vector3.zero;
                return;
            }

            GroundCheck();
            if (jumpBufferTimer > 0f) jumpBufferTimer -= Time.fixedDeltaTime;
            ApplyMovement();
            ApplyJump();
            ApplyGravity();
            UpdateAnimationSpeed();
        }

        // ------------------------------------------------------------- input

        void ReadInput()
        {
            var kb = Keyboard.current;
            if (kb == null || controlLocked || !IsAlive)
            {
                moveInput = Vector2.zero;
                sprintHeld = false;
                crouchHeld = false;
                jumpPressed = false;
                jumpHeld = false;
                return;
            }

            moveInput = Vector2.zero;
#if UNITY_EDITOR
            if (DebugInputEnabled)
            {
                moveInput = Vector2.ClampMagnitude(DebugMove, 1f);
                sprintHeld = DebugSprint;
                crouchHeld = DebugCrouch;
                jumpPressed = false;
                jumpHeld = DebugJumpHeld;
                return;
            }
#endif
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) moveInput.y += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) moveInput.y -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) moveInput.x += 1f;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) moveInput.x -= 1f;
            if (moveInput.sqrMagnitude > 1f) moveInput.Normalize();

            sprintHeld = kb.leftShiftKey.isPressed;
            crouchHeld = kb.leftCtrlKey.isPressed || kb.cKey.isPressed;
            jumpPressed = kb.spaceKey.wasPressedThisFrame;
            jumpHeld = kb.spaceKey.isPressed;

            if (jumpPressed) jumpBufferTimer = jumpBufferTime;
        }

        // ------------------------------------------------------------- ground

        void GroundCheck()
        {
            wasGrounded = IsGrounded;
            Vector3 origin = transform.position + Vector3.up * (groundCheckRadius + 0.04f);
            bool hitGround = Physics.SphereCast(origin, groundCheckRadius, Vector3.down,
                out var hit, groundCheckDistance, groundMask, QueryTriggerInteraction.Ignore);

            bool closeGround = hitGround && hit.distance <= groundCheckDistance + 0.02f;
            IsGrounded = closeGround && rb.linearVelocity.y <= 4f;

            if (IsGrounded)
            {
                coyoteTimer = coyoteTime;
                airJumpsLeft = extraAirJumps;
                if (!wasGrounded)
                {
                    float impact = Mathf.Abs(lastVerticalSpeed);
                    if (impact > 5.5f)
                    {
                        Effects.Dust(transform.position + Vector3.up * 0.08f, new Color(0.95f, 0.92f, 0.8f, 0.9f), 16, 2.4f);
                        if (CameraRig != null) CameraRig.Shake(Mathf.Clamp(impact * 0.006f, 0.02f, 0.14f), 0.18f);
                        AudioManager.EnsureInstance().PlaySfx("land", 0.7f);
                    }
                }
            }
            else if (coyoteTimer > 0f)
            {
                coyoteTimer -= Time.fixedDeltaTime;
            }

            lastVerticalSpeed = rb.linearVelocity.y;
        }

        // ------------------------------------------------------------- movement

        void ApplyMovement()
        {
            Vector3 camForward = CameraRig != null ? CameraRig.transform.forward : Vector3.forward;
            Vector3 camRight = CameraRig != null ? CameraRig.transform.right : Vector3.right;
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();

            Vector3 wishDir = (camForward * moveInput.y + camRight * moveInput.x);
            if (wishDir.sqrMagnitude > 1f) wishDir.Normalize();

            bool crouched = IsCrouching;
            float targetSpeed = crouched ? crouchSpeed : (IsSprinting ? sprintSpeed : walkSpeed);
            if (IsSliding) targetSpeed = Mathf.Max(crouchSpeed, CurrentSpeed - 9f * Time.fixedDeltaTime);

            Vector3 horizontal = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            Vector3 targetVelocity = wishDir * targetSpeed;
            float accel = (!IsGrounded ? airAcceleration : (wishDir.sqrMagnitude < 0.01f ? deceleration : acceleration));
            Vector3 next = Vector3.MoveTowards(horizontal, targetVelocity, accel * Time.fixedDeltaTime);

            rb.linearVelocity = new Vector3(next.x, rb.linearVelocity.y, next.z);

            if (wishDir.sqrMagnitude > 0.02f)
            {
                Quaternion targetRot = Quaternion.LookRotation(wishDir, Vector3.up);
                rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRot, rotationSpeed * Time.fixedDeltaTime));
            }
        }

        // ------------------------------------------------------------- jump

        void ApplyJump()
        {
            if (jumpBufferTimer <= 0f) return;

            if (IsGrounded || coyoteTimer > 0f)
            {
                Jump(jumpHeight, false);
                coyoteTimer = 0f;
                jumpBufferTimer = 0f;
            }
            else if (airJumpsLeft > 0)
            {
                Jump(doubleJumpHeight, true);
                airJumpsLeft--;
                jumpBufferTimer = 0f;
            }

            if (!jumpHeld && rb.linearVelocity.y > 0f)
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier, rb.linearVelocity.z);
        }

        void Jump(float height, bool isDouble)
        {
            float vel = Mathf.Sqrt(2f * Mathf.Abs(gravity) * height);
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, vel, rb.linearVelocity.z);
            SetAnimatorState(3);
            Effects.Dust(transform.position + Vector3.up * 0.05f, new Color(0.95f, 0.94f, 0.82f, 0.85f), isDouble ? 18 : 10, isDouble ? 2.6f : 1.6f);
            AudioManager.EnsureInstance().PlaySfx("jump", isDouble ? 0.75f : 1f);
            if (isDouble)
            {
                Effects.CreateBurst(transform.position + Vector3.up * 0.7f, new Color(0.4f, 0.95f, 1f), 22, 4f, 0.14f, 0.5f, 0f);
                if (CameraRig != null) CameraRig.Shake(0.035f, 0.12f);
            }
            IsGrounded = false;
            coyoteTimer = 0f;
        }

        void ApplyGravity()
        {
            if (!IsGrounded)
            {
                float vy = rb.linearVelocity.y + gravity * Time.fixedDeltaTime;
                if (vy < -maxFallSpeed) vy = -maxFallSpeed;
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, vy, rb.linearVelocity.z);
            }
            else if (rb.linearVelocity.y < -2f)
            {
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, -2f, rb.linearVelocity.z);
            }
        }

        // ------------------------------------------------------------- crouch / stamina

        void UpdateCrouchAndStamina(float dt)
        {
            if (!IsAlive || controlLocked)
            {
                IsSprinting = false;
                return;
            }

            bool wantCrouch = crouchHeld;
            bool movingFast = CurrentSpeed > walkSpeed * 0.85f;

            if (wantCrouch && !IsCrouching && IsGrounded && movingFast && !IsSliding)
            {
                IsSliding = true;
                IsCrouching = true;
                slideBoostTimer = slideDuration;
                SetCapsuleHeight(crouchHeight);
                Vector3 dir = rb.linearVelocity;
                dir.y = 0f;
                if (dir.sqrMagnitude < 0.1f) dir = transform.forward;
                dir.Normalize();
                rb.linearVelocity = dir * (Mathf.Max(CurrentSpeed, sprintSpeed) + slideBoost) + Vector3.up * rb.linearVelocity.y;
                AudioManager.EnsureInstance().PlaySfx("slide", 0.8f);
            }

            if (!IsSliding && wantCrouch && IsGrounded && !IsCrouching)
            {
                IsCrouching = true;
                SetCapsuleHeight(crouchHeight);
            }

            if (IsSliding)
            {
                slideBoostTimer -= dt;
                if (slideBoostTimer <= 0f || (!crouchHeld && CanStand()))
                {
                    IsSliding = false;
                }
            }

            if (IsCrouching)
            {
                if (!wantCrouch && !IsSliding && CanStand())
                {
                    IsCrouching = false;
                    SetCapsuleHeight(standHeight);
                }
            }

            if (IsSprinting && (!sprintHeld || IsCrouching || Stamina <= 0.5f || CurrentSpeed < 1f))
                IsSprinting = false;

            bool wantsSprint = sprintHeld && !IsCrouching && IsGrounded && moveInput.sqrMagnitude > 0.05f && Stamina > 1f;
            if (wantsSprint) IsSprinting = true;
            else if (!sprintHeld || IsCrouching) IsSprinting = false;

            if (IsSprinting)
            {
                Stamina = Mathf.Max(0f, Stamina - sprintDrain * dt);
                staminaTimer = regenDelay;
                if (Stamina <= 0.01f) IsSprinting = false;
            }
            else
            {
                if (staminaTimer > 0f) staminaTimer -= dt;
                else if (Stamina < maxStamina) Stamina = Mathf.Min(maxStamina, Stamina + staminaRegen * dt);
            }
        }

        float slideBoostTimer;

        bool CanStand()
        {
            float radius = col.radius * 0.95f;
            Vector3 bottom = transform.position + Vector3.up * (radius + 0.06f);
            Vector3 top = transform.position + Vector3.up * (standHeight - radius - 0.06f);
            int mask = groundMask.value != 0 ? groundMask.value : ~0;
            return !Physics.CheckCapsule(bottom, top, radius, mask, QueryTriggerInteraction.Ignore);
        }

        void SetCapsuleHeight(float height)
        {
            col.height = height;
            col.center = new Vector3(defaultCenter.x, height * 0.5f, defaultCenter.z);
        }

        // ------------------------------------------------------------- animator

        void UpdateAnimator()
        {
            if (anim == null) return;
            int state;
            if (!IsAlive) state = 7;
            else if (!IsGrounded) state = rb.linearVelocity.y > 0.4f ? 3 : 4;
            else if (IsSliding) state = 6;
            else if (IsCrouching) state = 5;
            else
            {
                float speed = CurrentSpeed;
                if (speed < 0.25f) state = 0;
                else if (speed < walkSpeed + 0.4f) state = 1;
                else state = 2;
            }
            SetAnimatorState(state);

            // keep the gait in step with actual ground speed
            if (state == 1)
            {
                var walk = anim["Walk"];
                if (walk != null) walk.speed = Mathf.Clamp(CurrentSpeed / 3.6f, 0.75f, 1.6f);
            }
            else if (state == 2)
            {
                var run = anim["Run"];
                if (run != null) run.speed = Mathf.Clamp(CurrentSpeed / 6.4f, 0.8f, 1.6f);
            }
        }

        void UpdateAnimationSpeed()
        {
            // gait speed so foot sliding stays low at any frame rate
        }

        void SetAnimatorState(int state)
        {
            if (anim == null || animState == state) return;
            animState = state;
            string clip = StateClips[Mathf.Clamp(state, 0, StateClips.Length - 1)];
            if (anim[clip] == null) return;

            if (state == 4)
            {
                anim.CrossFade("Fall", 0.08f);
                var fall = anim["Fall"];
                if (fall != null)
                {
                    fall.time = fall.length * 0.55f;
                    fall.speed = 0f;
                }
            }
            else if (state == 6)
            {
                anim.CrossFade("Slide", 0.08f);
                var slide = anim["Slide"];
                if (slide != null) slide.speed = 1.2f;
            }
            else if (state == 7)
            {
                anim.Play("Death");
            }
            else
            {
                anim.CrossFade(clip, 0.1f);
            }
        }

        // ------------------------------------------------------------- effects

        void UpdateEffects(float dt)
        {
            if (!IsAlive) return;

            if (sprintTrail != null)
                sprintTrail.emitting = IsSprinting && IsGrounded && CurrentSpeed > walkSpeed;

            footstepTimer -= dt;
            if (IsGrounded && CurrentSpeed > 1.2f && footstepTimer <= 0f)
            {
                footstepTimer = IsSprinting ? 0.24f : (IsCrouching ? 0.5f : 0.36f);
                Vector3 pos = transform.position + Vector3.up * 0.05f;
                Effects.Dust(pos, new Color(0.93f, 0.9f, 0.78f, 0.5f), 5, 0.9f);
                AudioManager.EnsureInstance().PlaySfx("footstep", 0.4f);
            }
        }

        // ------------------------------------------------------------- damage / respawn

        public void TakeHit(Vector3 source, int damage = 1)
        {
            if (!IsAlive || invulnTimer > 0f) return;
            var gm = GameManager.Instance;
            if (gm == null || !gm.IsPlaying) return;

            invulnTimer = 1.6f;
            Effects.CreateBurst(transform.position + Vector3.up * 0.9f, new Color(1f, 0.35f, 0.2f), 30, 7f, 0.18f, 0.6f, 0.3f);
            Effects.Dust(transform.position, new Color(0.9f, 0.6f, 0.4f, 0.9f), 18, 3.4f);
            AudioManager.EnsureInstance().PlaySfx("hit", 1f);
            if (CameraRig != null) CameraRig.Shake(0.28f, 0.35f);
            if (UIManager.Instance != null) UIManager.Instance.FlashDamage();

            Vector3 dir = transform.position - source;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) dir = -transform.forward;
            dir.Normalize();
            rb.linearVelocity = dir * 9f + Vector3.up * 6f;
            controlLocked = true;
            IsSprinting = false;
            IsSliding = false;

            gm.OnPlayerHit();
            if (!gm.IsPlaying) return;
            StartCoroutine(RespawnRoutine(0.8f));
        }

        void OnFall()
        {
            if (!IsAlive) return;
            var gm = GameManager.Instance;
            if (gm == null || !gm.IsPlaying) return;

            IsAlive = false;
            controlLocked = true;
            gm.OnPlayerFell();
            if (!gm.IsPlaying) return;
            StartCoroutine(FallRespawnRoutine());
        }

        IEnumerator FallRespawnRoutine()
        {
            if (UIManager.Instance != null) UIManager.Instance.FadeToBlack(0.35f);
            yield return new WaitForSecondsRealtime(0.4f);
            if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) yield break;
            Vector3 point = GameManager.Instance.RespawnPoint;
            Teleport(point + Vector3.up * 0.1f, true);
            IsAlive = true;
            controlLocked = false;
            invulnTimer = 1.4f;
            if (UIManager.Instance != null) UIManager.Instance.FadeFromBlack(0.35f);
            AudioManager.EnsureInstance().PlaySfx("respawn", 0.9f);
        }

        IEnumerator RespawnRoutine(float delay)
        {
            yield return new WaitForSecondsRealtime(delay);
            if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
            {
                controlLocked = true;
                yield break;
            }
            Teleport(GameManager.Instance.RespawnPoint + Vector3.up * 0.1f, true);
            rb.linearVelocity = Vector3.zero;
            invulnTimer = 1.6f;
            IsCrouching = false;
            SetCapsuleHeight(standHeight);
            yield return new WaitForSecondsRealtime(0.05f);
            controlLocked = false;
            IsAlive = true;
            AudioManager.EnsureInstance().PlaySfx("respawn", 0.85f);
        }

        public void Teleport(Vector3 position, bool snapCamera = false)
        {
            if (transform.parent != null) transform.SetParent(null, true);
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = position;
            transform.position = position;
            Physics.SyncTransforms();
            IsCrouching = false;
            IsSliding = false;
            slideBoostTimer = 0f;
            SetCapsuleHeight(standHeight);
            IsAlive = true;
            controlLocked = false;
            if (snapCamera && CameraRig != null) CameraRig.Snap();
        }

        public void KnockUp()
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 6f, rb.linearVelocity.z);
        }

        public void AddPlatformMotion(Vector3 delta, Transform platform)
        {
            if (platform != null && transform.parent != platform)
                transform.SetParent(platform, true);
            if (delta.sqrMagnitude > 0f)
                rb.position += delta;
        }

        public void RemovePlatform(Transform platform)
        {
            if (platform != null && transform.parent == platform)
                transform.SetParent(null, true);
        }

        /// <summary>Called by kill volumes when the player drops out of the world.</summary>
        public void FallOut() => OnFall();

        public void ResetToSpawn(Vector3 spawn)
        {
            Teleport(spawn, true);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position + Vector3.up * (groundCheckRadius + 0.04f), groundCheckRadius);
        }
    }
}
