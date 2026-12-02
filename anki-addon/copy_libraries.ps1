# Copies the libraries the Anki add-on uses from the checkout's venv into the add-on's _lib folder, which the add-on puts on Python's path:
# Anki's own Python has none of them.
$checkout = Split-Path -Parent $PSScriptRoot

$sourceDir = Join-Path $checkout "venv\lib\site-packages"
$targetDir = Join-Path $PSScriptRoot "addon\_lib"

# One line per library and its dependencies
$pipLibrariesToCopy = @(
    "typed_linq_collections",
    "pyperclip",
    "beartype",
    "autoslot.py"
)

# Create the target directory if it doesn't exist
New-Item -ItemType Directory -Path $targetDir -Force | Out-Null

# Copy the pip libraries
foreach ($library in $pipLibrariesToCopy) {
    $sourcePath = Join-Path $sourceDir $library
    $targetPath = Join-Path $targetDir $library

    Write-Host "Copying $sourcePath       =>       $targetPath"

    $isDir = Test-Path $sourcePath -PathType Container

    # Remove the existing target if it exists
    if (Test-Path $targetPath) {
        Remove-Item $targetPath -Recurse -Force
    }

    # Copy directory or file
    if ($isDir) {
        Copy-Item $sourcePath $targetPath -Recurse
    } else {
        Copy-Item $sourcePath $targetPath
    }
}

Write-Host "Libraries copied successfully!"
