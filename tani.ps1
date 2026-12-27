Add-Type -AssemblyName System.Drawing, System.Windows.Forms
Add-Type @"
using System; using System.Runtime.InteropServices;
public class W { [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr a, int x, int y, int w, int he, uint f);
[DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int c);
[DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
[DllImport("user32.dll")] public static extern void mouse_event(uint f, int x, int y, uint d, IntPtr e);
[DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
[DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
[StructLayout(LayoutKind.Sequential)] public struct R { public int L,T,Rt,B; }
[DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out R r);
[DllImport("user32.dll")] public static extern bool GetClientRect(IntPtr h, out R r); }
"@
[W]::SetProcessDPIAware() | Out-Null
try { Set-DisplayResolution -Width 1920 -Height 1080 -Force } catch { "cozunurluk: $_" }; Start-Sleep 3
$scr = [System.Windows.Forms.Screen]::PrimaryScreen; "Ekran: $($scr.Bounds) calisma: $($scr.WorkingArea)"
$ayar = Join-Path $env:APPDATA "Technoscope\VmixKonukPaneli.txt"
$yedek = Get-Content $ayar -Encoding UTF8
function Cek($p, $ad) {
  $r = New-Object W+R; $c = New-Object W+R; [W]::GetWindowRect($p.MainWindowHandle, [ref]$r) | Out-Null; [W]::GetClientRect($p.MainWindowHandle, [ref]$c) | Out-Null
  "$ad pencere $($r.L),$($r.T) $($r.Rt-$r.L)x$($r.B-$r.T) istemci $($c.Rt)x$($c.B)"
  $b = New-Object System.Drawing.Bitmap $scr.Bounds.Width, $scr.Bounds.Height
  $g = [System.Drawing.Graphics]::FromImage($b); $g.CopyFromScreen(0,0,0,0,$b.Size); $b.Save("$PWD\ekran\tani-$ad.png"); $g.Dispose(); $b.Dispose()
}
($yedek | Where-Object { $_ -notmatch '^AYAR\|olcek' }) + "AYAR|olcek|130" | Out-File -Encoding utf8 $ayar
Remove-Item ekran/tani-*.png
$p = Start-Process ".\$env:EXE" -PassThru; Start-Sleep 6; $p.Refresh(); $h = $p.MainWindowHandle
[W]::SetForegroundWindow($h) | Out-Null
[W]::ShowWindow($h, 3) | Out-Null; Start-Sleep 2
$c = New-Object W+R; [W]::GetClientRect($h, [ref]$c) | Out-Null; $kx = $c.Rt / 980; $ky = $c.B / 690; $ust = $scr.WorkingArea.Height - $c.B
function Tikla($x, $y) { [W]::SetCursorPos([int]($x*$kx), [int]($y*$ky + $ust)) | Out-Null; [W]::mouse_event(2,0,0,0,[IntPtr]::Zero); [W]::mouse_event(4,0,0,0,[IntPtr]::Zero); Start-Sleep -Milliseconds 900 }
for ($i = 0; $i -lt 7; $i++) { Tikla (12 + $i*137 + 67) 143; Cek $p "tam-$i" }
Tikla (12 + 3*137 + 67) 143; Tikla 886 176; Cek $p "tam-3b"
Tikla (12 + 137 + 67) 143; Tikla 527 177; Cek $p "tam-1b"
[W]::ShowWindow($h, 9) | Out-Null; Start-Sleep 2; Cek $p "geri"
Stop-Process -Id $p.Id -Force
$yedek | Out-File -Encoding utf8 $ayar
