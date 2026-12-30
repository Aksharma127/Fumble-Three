# Mapzen Terrarium tiles at zoom 12. North at row zero. Little endian signed metre samples.
$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
$cache=Join-Path $root 'Library\GomeraTiles'
[void][IO.Directory]::CreateDirectory($cache)
Add-Type -AssemblyName System.Drawing
$dst=Join-Path $root 'Assets\FumbleThree\Editor\Gomera.bytes'
$grid=[int16[]]::new(1024*1024)
foreach($x in 1850..1853){foreach($y in 1713..1716){
    $file=Join-Path $cache "$x-$y.png"
    if(!(Test-Path -LiteralPath $file)){
        & curl.exe --fail --retry 3 --max-time 60 -sSL "https://s3.amazonaws.com/elevation-tiles-prod/terrarium/12/$x/$y.png" -o $file
        if($LASTEXITCODE){throw "Could not retrieve $file"}
    }
    $bmp=[Drawing.Bitmap]::new($file)
    try{
        if($bmp.Width -ne 256 -or $bmp.Height -ne 256){throw 'Expected a 256 pixel tile'}
        for($j=0;$j -lt 256;$j++){
            $base=(($y-1713)*256+$j)*1024+($x-1850)*256
            for($i=0;$i -lt 256;$i++){
                $c=$bmp.GetPixel($i,$j)
                $grid[$base+$i]=[int]$c.R*256+$c.G-32768
            }
        }
    }finally{$bmp.Dispose()}
}}
$bytes=[byte[]]::new(2097152)
[Buffer]::BlockCopy($grid,0,$bytes,0,$bytes.Length)
[IO.File]::WriteAllBytes($dst,$bytes)
Get-FileHash -LiteralPath $dst -Algorithm SHA256|Format-List Hash
if($args -contains '-Preview'){
    for($row=0;$row -lt 840;$row+=20){
        $r='{0,4} ' -f $row
        for($x=0;$x -lt 1024;$x+=10){
            $n=$grid[$row*1024+$x]
            $r+=if($n -lt 1){' '}else{'.:;+=ox#%@'[([Math]::Min([int][Math]::Floor($n/160),9))]}
        }
        $r
    }
}
