using System;
using System.Drawing;
using System.Drawing.Imaging;
public class Poster {
static double sat(double a){return Math.Min(1,Math.Max(0,a));}
static int clip(double a){return (int)(255*sat(a/255)+.5);}
static Color mix(Color a,Color b,double t){t=sat(t);return Color.FromArgb(clip(a.R+(b.R-a.R)*t),clip(a.G+(b.G-a.G)*t),clip(a.B+(b.B-a.B)*t));}
public static void Compose(string src,string bg,string dest,string proof){
using(var f=new Bitmap(src))using(var b=new Bitmap(bg)){
int w=f.Width,h=f.Height;
var lum=new double[w*h];var mask=new double[w*h];
var colors=new Color[w*h];
int[] codes={0x101023,0x212037,0x35324b,0x53516b,0x85809b,0xbdbbd3,0xe6e7f6,0xfff8f6,0x294461,0x51789b,0x99b7d6,0x471534,0x842048,0xc51862,0xf52683,0xff73ab,0x713551,0xb35b62,0xe69483,0xffc2a4,0xffe0ca,0xffefe0,0x12368c,0x1664e9,0x36c9f1,0x8775f2,0xbc94ff};
var pal=Array.ConvertAll(codes,z=>Color.FromArgb(z|unchecked((int)0xff000000)));
for(int y=0;y<h;y++)for(int x=0;x<w;x++){
var c=f.GetPixel(x,y);int i=x+y*w;
colors[i]=c;lum[i]=.3*c.R+.55*c.G+.15*c.B;
mask[i]=sat((249-Math.Min(c.R,Math.Min(c.G,c.B)))/14.0);
}
for(int x=403;x<=486;x++){
int top=(int)Math.Round(x<429?314-(x-403)*.48:x<456?301.5-(x-429)*.79:280);
for(int y=top;y<377;y++)mask[y*w+x]=1;
}
for(int y=30;y<h-20;y++)for(int x=200;x<930;x++){
int i=x+y*w;double m=mask[i];
if(m==0)continue;
Color back=b.GetPixel(x,y);
if(m>0){
var c=colors[i];
if(y>460 && lum[i]>65){
double low=lum[i];bool border=false;int id=i;
for(int a=-2;a<=2;a++)for(int k=-2;k<=2;k++){
int j=i+a*w+k;if(mask[j]==0)border=true;
if(lum[j]<low){low=lum[j];id=j;}}
if(border && lum[i]>low+18){
m*=sat((251-lum[i])/(251-low));c=colors[id];}}
double r=0,g=0,bv=0,n=0;
int rad=y<270?3:6;
for(int a=-rad;a<=rad;a++)for(int k=-rad;k<=rad;k++){
int j=i+a*w+k;var p=colors[j];
double u=p.R-c.R,v=p.G-c.G,t=p.B-c.B;
double z=(u*u+v*v+t*t)/3500.0;
double weight=mask[j]/(1+z*z+(a*a+k*k)/28.0);
r+=weight*p.R;g+=weight*p.G;bv+=weight*p.B;n+=weight;}
r/=n;g/=n;bv/=n;
double best=1e9,next=1e9; Color tone=pal[0],alt=tone;
foreach(Color p in pal){
double u=p.R-r,v=p.G-g,t=p.B-bv;
double dist=u*u+1.25*v*v+t*t;
if(dist<best){next=best;alt=tone;best=dist;tone=p;}
else if(dist<next){next=dist;alt=p;}}
tone=mix(tone,alt,.5*sat(1-(next-best)/530));
tone=mix(tone,c,.14);back=mix(back,tone,m);}
b.SetPixel(x,y,back);
}
b.Save(dest,ImageFormat.Png);
using(var v=new Bitmap(b,750,1000))v.Save(proof,ImageFormat.Jpeg);
}}}



