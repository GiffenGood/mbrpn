# Renders icon.svg to the PNG icons in wwwroot, using Edge. Only needed after editing the SVG.
$ErrorActionPreference = 'Stop'
$edge = "${env:ProgramFiles(x86)}\Microsoft\Edge\Application\msedge.exe"
$out = Join-Path $PSScriptRoot '..\..\src\MBRPN.Web\wwwroot' | Resolve-Path
$temp = Join-Path ([IO.Path]::GetTempPath()) "mbrpn-icons-$PID"
New-Item -ItemType Directory $temp | Out-Null
$svg = [IO.File]::ReadAllText((Join-Path $PSScriptRoot 'icon.svg'))

# Phones cut these to their own shape, so the background fills the square. Maskable icons
# may be cut to a circle 80% wide, so their art is smaller.
$square = $svg.Replace('rx="104"', '')
$maskable = $square.Replace('<g id="art">', '<g id="art" transform="translate(256 256) scale(0.72) translate(-256 -258)">')

function Export-Icon([string]$source, [int]$size, [string]$name) {
    # Edge has a minimum window size, so the icon is cut out of a larger screenshot.
    $page = Join-Path $temp 'icon.html'
    $style = "html,body{margin:0;background:transparent;overflow:hidden}svg{display:block;width:${size}px;height:${size}px}"
    [IO.File]::WriteAllText($page, "<!DOCTYPE html><style>$style</style>$source")
    $shot = Join-Path $temp 'shot.png'
    if (Test-Path $shot) { Remove-Item $shot }
    Start-Process $edge -Wait -ArgumentList @('--headless', '--disable-gpu', '--hide-scrollbars',
        '--force-device-scale-factor=1', '--default-background-color=00000000', '--window-size=800,800',
        "--user-data-dir=`"$temp\profile`"", "--screenshot=`"$shot`"", "`"$page`"")
    Add-Type -AssemblyName System.Drawing
    $full = [Drawing.Bitmap]::new($shot)
    $icon = $full.Clone([Drawing.Rectangle]::new(0, 0, $size, $size), $full.PixelFormat)
    $icon.Save((Join-Path $out $name), [Drawing.Imaging.ImageFormat]::Png)
    $icon.Dispose(); $full.Dispose()
}

Export-Icon $svg 32 'favicon.png'
Export-Icon $svg 192 'icon-192.png'
Export-Icon $svg 512 'icon-512.png'
Export-Icon $maskable 512 'icon-maskable-512.png'
Export-Icon $square 180 'apple-touch-icon.png'
Remove-Item $temp -Recurse -Force
