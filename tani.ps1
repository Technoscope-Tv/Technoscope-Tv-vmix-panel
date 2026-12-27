Add-Type -AssemblyName System.Drawing, System.Windows.Forms
Add-Type @"
using System; using System.Runtime.InteropServices;
public class W { [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr a, int x, int y, int w, int he, uint f);
[DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int c);
[StructLayout(LayoutKind.Sequential)] public struct R { public int L,T,Rt,B; }
[DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out R r);
[DllImport("user32.dll")] public static extern bool GetClientRect(IntPtr h, out R r); }
"@
$scr = [System.Windows.Forms.Screen]::PrimaryScreen; "Ekran: $($scr.Bounds) calisma: $($scr.WorkingArea)"
$ayar = Join-Path $env:APPDATA "Technoscope\VmixKonukPaneli.txt"
$yedek = Get-Content $ayar -Encoding UTF8
function Cek($p, $ad) {
  $r = New-Object W+R; $c = New-Object W+R; [W]::GetWindowRect($p.MainWindowHandle, [ref]$r) | Out-Null; [W]::GetClientRect($p.MainWindowHandle, [ref]$c) | Out-Null
  "$ad pencere $($r.L),$($r.T) $($r.Rt-$r.L)x$($r.B-$r.T) istemci $($c.Rt)x$($c.B)"
  $b = New-Object System.Drawing.Bitmap $scr.Bounds.Width, $scr.Bounds.Height
  $g = [System.Drawing.Graphics]::FromImage($b); $g.CopyFromScreen(0,0,0,0,$b.Size); $b.Save("$PWD\ekran\tani-$ad.png"); $g.Dispose(); $b.Dispose()
}
foreach ($o in 75, 153) {
  ($yedek | Where-Object { $_ -notmatch '^AYAR\|olcek' }) + "AYAR|olcek|$o" | Out-File -Encoding utf8 $ayar
  $p = Start-Process ".\$env:EXE" -PassThru; Start-Sleep 7; $p.Refresh()
  Cek $p "$o-1-acilis"
  [W]::SetWindowPos($p.MainWindowHandle, [IntPtr]::Zero, 5, 5, 960, 640, 4) | Out-Null; Start-Sleep 2; Cek $p "$o-2-disaridan"
  [W]::ShowWindow($p.MainWindowHandle, 3) | Out-Null; Start-Sleep 2; Cek $p "$o-3-buyut"
  [W]::ShowWindow($p.MainWindowHandle, 9) | Out-Null; Start-Sleep 2; Cek $p "$o-4-geri"
  Stop-Process -Id $p.Id -Force; Start-Sleep 1
}
$yedek | Out-File -Encoding utf8 $ayar
