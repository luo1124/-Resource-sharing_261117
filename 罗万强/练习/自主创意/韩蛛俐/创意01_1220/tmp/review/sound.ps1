Add-Type -AssemblyName System.Speech
$s=New-Object System.Speech.Synthesis.SpeechSynthesizer
$s.SelectVoice('Microsoft Kangkang')
$s.Rate=0
$i=0
foreach($line in @("单脚，能站稳吗？","先用 A I 建模。","分件打印。","这里藏根桩。","慢慢描上粉边。","你看，稳了。")){
$fn=Join-Path (Resolve-Path 'tmp/review') "$i.wav"
$s.SetOutputToWaveFile($fn)
$s.Speak($line)
$s.SetOutputToNull()
$i++
}
$s.Dispose()
