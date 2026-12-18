<#
.SYNOPSIS
    Builds SkyVault for WebGL, publishes it to GitHub Pages (gh-pages branch)
    and creates the zip for an itch.io HTML5 upload.

.DESCRIPTION
    Requirements:
      * Unity 6000.3.26f1 with the "WebGL Build Support" module installed.
      * The Unity Editor closed while the batch build runs.
      * git credentials for the GitHub remote (Git Credential Manager).
      * Network access to GitHub when publishing.

    Output:
      Builds\WebGL\                  -> raw WebGL build (index.html at root)
      Builds\SkyVault-WebGL-itch.zip -> upload this file to itch.io (HTML5)
      Builds\webgl-build.log         -> Unity batch build log

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File scripts\deploy-web.ps1

.EXAMPLE
    # Only refresh the itch zip and gh-pages branch from an existing build
    powershell -ExecutionPolicy Bypass -File scripts\deploy-web.ps1 -SkipBuild
#>
param(
    [switch]$SkipBuild,
    [switch]$SkipPages,
    [switch]$SkipItchZip,
    [string]$Message = "Deploy SkyVault WebGL build",
    [string]$UnityPath = "C:\Program Files\Unity\Hub\Editor\6000.3.26f1\Editor\Unity.exe"
)

$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $PSScriptRoot
$webglDir = Join-Path $root 'Builds\WebGL'
$indexFile = Join-Path $webglDir 'index.html'
$zipFile = Join-Path $root 'Builds\SkyVault-WebGL-itch.zip'
$logFile = Join-Path $root 'Builds\webgl-build.log'
$buildMethod = 'StylizedPlatformer.EditorTools.WebGLBuilder.BuildWebGLBatch'

function Invoke-Git {
    param([string[]]$GitArgs)
    & git @GitArgs
    if ($LASTEXITCODE -ne 0) { throw "git $($GitArgs -join ' ') failed (exit $LASTEXITCODE)" }
}

# ------------------------------------------------------------------ 1. build
if (-not $SkipBuild) {
    $openEditor = Get-Process Unity -ErrorAction SilentlyContinue |
        Where-Object { $_.Path -and $_.Path -like '*\Editor\Unity.exe' }
    if ($openEditor) {
        throw "The Unity Editor is open (PID $($openEditor.Id -join ', ')). Save your work, close it, then run this script again (batch builds need the project to themselves)."
    }
    if (-not (Test-Path $UnityPath)) {
        throw "Unity 6000.3.26f1 was not found at '$UnityPath'. Pass -UnityPath <path to Unity.exe> if it is installed elsewhere."
    }
    New-Item -ItemType Directory -Force -Path (Split-Path -Parent $logFile) | Out-Null
    if (Test-Path $logFile) { Remove-Item $logFile -Force }

    Write-Host '==> Building WebGL (Unity batch mode)...'
    & $UnityPath -batchmode -quit `
        -projectPath $root `
        -buildTarget WebGL `
        -executeMethod $buildMethod `
        -logFile $logFile
    if ($LASTEXITCODE -ne 0) {
        throw "Unity WebGL build failed (exit $LASTEXITCODE). See $logFile"
    }
    Write-Host '    Build finished.'
}

if (-not (Test-Path $indexFile)) {
    throw "No WebGL build found at '$webglDir'. Run without -SkipBuild first."
}

$sizeMb = [math]::Round(((Get-ChildItem $webglDir -Recurse -File | Measure-Object Length -Sum).Sum / 1MB), 1)
Write-Host "    WebGL build: $webglDir ($sizeMb MB)"

# ------------------------------------------------------------- 2. itch.io zip
if (-not $SkipItchZip) {
    Add-Type -AssemblyName System.IO.Compression
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    if (Test-Path $zipFile) { Remove-Item $zipFile -Force }
    # Build entries by hand with forward slashes: .NET Framework's
    # CreateFromDirectory writes backslashes, which some unzip tools on
    # Linux (including itch.io's processor) do not treat as folders.
    $zip = [System.IO.Compression.ZipFile]::Open($zipFile, [System.IO.Compression.ZipArchiveMode]::Create)
    try {
        foreach ($file in Get-ChildItem -LiteralPath $webglDir -Recurse -File) {
            $rel = $file.FullName.Substring($webglDir.Length + 1).Replace('\', '/')
            [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile(
                $zip, $file.FullName, $rel,
                [System.IO.Compression.CompressionLevel]::Optimal) | Out-Null
        }
    }
    finally { $zip.Dispose() }
    $zipMb = [math]::Round((Get-Item $zipFile).Length / 1MB, 1)
    Write-Host "==> itch.io zip: $zipFile ($zipMb MB)"
}

# ---------------------------------------------------------- 3. GitHub Pages
if (-not $SkipPages) {
    $remote = (Invoke-Git -GitArgs @('-C', $root, 'remote', 'get-url', 'origin') | Select-Object -Last 1).Trim()
    $stamp = Get-Date -Format 'yyyyMMdd-HHmmss'
    $tmp = Join-Path $env:TEMP "skyvault-gh-pages-$stamp"

    Write-Host "==> Publishing $webglDir to gh-pages on $remote ..."
    try {
        Invoke-Git -GitArgs @('clone', '--quiet', '--no-checkout', $remote, $tmp)

        & git -C $tmp ls-remote --exit-code --heads origin gh-pages 2>$null | Out-Null
        $hasPagesBranch = ($LASTEXITCODE -eq 0)

        if ($hasPagesBranch) {
            Invoke-Git -GitArgs @('-C', $tmp, 'checkout', '--quiet', '-B', 'gh-pages', 'origin/gh-pages')
        }
        else {
            Invoke-Git -GitArgs @('-C', $tmp, 'checkout', '--quiet', '--orphan', 'gh-pages')
        }

        # gh-pages must contain ONLY the web build. A fresh clone or orphan
        # checkout can keep files from the default branch around, including its
        # .gitignore, which would silently exclude Build/ from the commit.
        & git -C $tmp rm -r --cached --quiet --ignore-unmatch . 2>$null | Out-Null
        Get-ChildItem -LiteralPath $tmp -Force |
            Where-Object { $_.Name -ne '.git' } |
            Remove-Item -Recurse -Force

        Copy-Item -Path (Join-Path $webglDir '*') -Destination $tmp -Recurse -Force
        # Tell GitHub Pages to serve the files as-is (skip Jekyll processing).
        Set-Content -Path (Join-Path $tmp '.nojekyll') -Value '' -NoNewline -Encoding ASCII

        Invoke-Git -GitArgs @('-C', $tmp, 'add', '-A', '-f')
        & git -C $tmp diff --cached --quiet
        if ($LASTEXITCODE -eq 0) {
            Write-Host '    gh-pages is already up to date; nothing to commit.'
        }
        else {
            Invoke-Git -GitArgs @('-C', $tmp, 'commit', '--quiet', '-m', $Message)
            Invoke-Git -GitArgs @('-C', $tmp, 'push', '--quiet', 'origin', 'gh-pages')
            Write-Host '    gh-pages updated.'
        }

        if ($remote -match 'github\.com[:/](?<owner>[^/]+)/(?<repo>[^/.]+)(\.git)?$') {
            $pagesUrl = "https://$($Matches.owner).github.io/$($Matches.repo)/"
            Write-Host "    GitHub Pages URL: $pagesUrl"
            Write-Host '    (First deploy only: enable it in GitHub > Settings > Pages > Source: gh-pages / root.)'
        }
    }
    finally {
        if (Test-Path $tmp) {
            Get-ChildItem -LiteralPath $tmp -Recurse -Force -ErrorAction SilentlyContinue |
                Where-Object { -not $_.PSIsContainer -and ($_.Attributes -band [IO.FileAttributes]::ReadOnly) } |
                ForEach-Object { $_.Attributes = 'Normal' }
            Remove-Item -LiteralPath $tmp -Recurse -Force -ErrorAction SilentlyContinue
        }
    }
}

Write-Host ''
Write-Host 'Done.'
if (-not $SkipItchZip) {
    Write-Host "  itch.io : upload Builds\SkyVault-WebGL-itch.zip to your HTML5 game page (index.html is at the zip root)."
}
if (-not $SkipPages) {
    Write-Host '  Pages   : repo > Settings > Pages > Deploy from a branch > gh-pages > / (root).'
}
