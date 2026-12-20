from pathlib import Path
from io import BytesIO
import numpy as np,subprocess,wave
folder=Path('tmp/review');dst=Path('output/韩蛛俐_15秒试片')
base=Path('tmp/pdfs/v2.py').read_text('utf-8-sig').split('def frame(')[0]
base=base.replace('h=33 if close else 56','h=72-34*move').replace('if close:arrow(78,100,78,58)','if close:pass').replace('else:arrow(26,101,26,86)','else:pass')
base=base.replace("'#D8DFEA'","'#394462'").replace("'#AEBBD0'","'#25314B'").replace('[-8,58,2,58,12,51,28,43]', '[-8,58,2,58,12,51,28,43]').replace(' oval(0,137,24,5);', ''' if col==M:
  poly([-5,124,3,124,4,130,-5,130],'#FF548E',K,.7/s)
  poly([-24,137,-22,146,-9,149,17,148,23,144,24,137],'#5D536E',K,.7/s)
  c.setFillColor(HexColor('#6BA7FA'));c.ellipse(-23,133,23,141,fill=1,stroke=0)
 oval(0,137,24,5);''')
exec(base.replace('c=canvas.Canvas(file,pagesize=(595,842))','c=canvas.Canvas(BytesIO(),pagesize=(595,842))'))
ff=str(next(folder.rglob('ffmpeg*.exe')))
def wavewrite(fn,signal):
 with wave.open(str(fn),'wb') as w:
  w.setparams((1,2,22050,len(signal),'NONE','NONE'));w.writeframes(np.clip(signal,-31000,31000).astype('<i2').tobytes())
voices2=['单脚，能站稳吗？','先用 AI 建模。','分件打印。','这里藏根桩。','慢慢描上粉边。','你看，稳了。']
timing=[.1,2.6,4.6,6.65,9,12.58]; audio=np.zeros(15*22050)
def stamp(t):return '00:00:%02d,%03d'%(int(t),round(1000*(t%1)))
with open(dst/'线稿样片_男声.srt','w',encoding='utf-8-sig') as sr:
 for i,start in enumerate(timing):
  with wave.open(str(folder/f'{i}.wav')) as w:sig=np.frombuffer(w.readframes(w.getnframes()),dtype='<i2').astype(float)
  a,b=np.where(abs(sig)>240)[0][[0,-1]]
  sig=sig[a-700:b+1450];idx=int(start*22050)-700
  audio[idx:idx+len(sig)]+=sig*18500/np.max(abs(sig))
  stop=start+(b-a)/22050+.12
  print(i,start,stop)
  print(i+1,stamp(start)+' --> '+stamp(stop),voices2[i],'',file=sr,sep='\n')
rng=np.random.default_rng(3)
def noise(t,d,vol,freq=0):
 a=int(t*22050);s=np.arange(int(d*22050))/22050
 if freq:vals=np.sin(2*np.pi*s*freq)*np.exp(-6*s/d)
 else:vals=np.convolve(rng.normal(size=len(s)),np.ones(6)/6,'same')*np.sin(np.pi*s/d)**.6
 audio[a:a+len(s)]+=vol*vals
noise(.12,.68,1200);noise(2.5,.08,5200,1050);noise(4.54,2,450,126);noise(5,1.4,210);noise(7.77,.09,7500,348);noise(7.78,.12,2200,720);noise(9.12,1.7,920);noise(11.5,.19,7000,168);noise(12.16,.28,620)
wavewrite(folder/'vo.wav',audio)
def ease(v):
 k=max(0,min(v,1));return k*k*(3-2*k)
def plate(sec):
 global c,move
 buf=BytesIO();c=canvas.Canvas(buf,pagesize=(108,192));c.translate(0,192);c.scale(1,-1);fill(0,0,108,192,'#F3F5F8')
 for a,b in [(8,24),(24,16),(94,22)]:oval(a,b,5,5,L,1.5)
 line([0,145,108,145],L,.65)
 if sec<.8:
  grid();foot(139);v=ease(sec/.8);line([25,140,25+49*v,140],M,1.4);pen(25+49*v,140,18)
 elif sec<2.5:
  tablet();v=ease((sec-.82)/1.3)
  if sec<1.25:rough()
  else:fig(47,30,.9,G);pen(51+23*v,79-12*v,-26)
 elif sec<3.65:
  viewport();fig(47,22,.94,G);oval(30,174,6,6,M)
 elif sec<4.5:viewport();side()
 elif sec<6.5:
  move=ease((sec-4.5)/2);printer(False)
 elif sec<8.5:
  v=ease((sec-6.86)/.92);yy=111+28*v
  if yy+17<139:box(43,yy,11,17,M)
  elif yy<139:box(43,yy,11,139-yy,M)
  rock(139);oval(49,139,7,2,M) if yy<137 else None;foot(yy);hand(13,161)
 elif sec<11.5:
  v=ease((sec-8.8)/2.08);x=18+64*v;y=114-39*v
  poly([-8,106,45,72,84,49,114,62,119,102,88,129,47,125,4,158],K)
  line([18,114,82,75],F,2);line([18,114,x,y],M,2.4)
  line([48,122,84,94,68,118],L);hand(2,153);pen(x+28*ease((sec-10.9)/.6),y-26*ease((sec-10.9)/.6),-53,True)
 else:
  oval(51,183,86,27,G);fig(47,14,1.06);hand(20-65*ease((sec-11.65)/.85),172)
 c.scale(1,-1);c.setFont('B',3);c.setFillColor(HexColor(K))
 if sec<13.48:
  name=['平板起稿','AI 建模','光固化打印','白件试装','手绘上色','松手验证'][sum(sec>=x for x in [2.5,4.5,6.5,8.5,11.5])]
  c.drawString(4,-5.3,'线稿预演     /     '+name)
 c.showPage();c.save()
 pdf=pypdfium2.PdfDocument(buf.getvalue());im=pdf[0].render(scale=5).to_pil().convert('RGB')
 return im.tobytes()
def run(cmd):subprocess.run([ff,'-loglevel','error','-y',*map(str,cmd)],check=True)
orig=folder/'animatic30.mp4'
p=subprocess.Popen([ff,'-loglevel','error','-y','-f','rawvideo','-pixel_format','rgb24','-video_size','540x960','-framerate','15','-i','-','-c:v','libx264','-preset','veryfast','-pix_fmt','yuv420p','-crf','15',str(orig)],stdin=subprocess.PIPE)
for i in range(450):p.stdin.write(plate((i/15)/2))
p.stdin.close();assert p.wait()==0
run(['-i',orig,'-i',folder/'vo.wav','-vf','settb=1/30,setpts=PTS/2,scale=720:1280:flags=lanczos','-r','30','-c:v','libx264','-crf','16','-preset','veryfast','-c:a','aac','-b:a','112k','-movflags','+faststart','-t','15',dst/'韩蛛俐_线稿节奏预演_2x_15s.mp4'])

