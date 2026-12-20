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
var ink=Color.FromArgb(15,12,31);
for(int y=0;y<h;y++)for(int x=0;x<w;x++){
var c=f.GetPixel(x,y);int i=x+y*w;
lum[i]=.3*c.R+.55*c.G+.15*c.B;
mask[i]=sat((249-Math.Min(c.R,Math.Min(c.G,c.B)))/14.0);
}
for(int x=403;x<=486;x++){
int top=(int)Math.Round(x<429?314-(x-403)*.48:x<456?301.5-(x-429)*.79:280);
for(int y=top;y<377;y++)mask[y*w+x]=1;
}
for(int y=30;y<h-20;y++)for(int x=200;x<930;x++){
int i=x+y*w;double m=mask[i],d=99;
if(m<1){
for(int a=-6;a<=6;a++)for(int k=-6;k<=6;k++){
if(mask[i+a*w+k]>.6)d=Math.Min(d,a*a+k*k);}
if(d>36)continue;
d=Math.Sqrt(d);}
Color back=b.GetPixel(x,y);
if(m<1){
back=mix(back,Color.White,6-d);
back=mix(back,x<530?Color.FromArgb(25,222,237):Color.FromArgb(255,38,144),3.65-d);
back=mix(back,ink,2.4-d);}
if(m>0){
var c=f.GetPixel(x,y);
double l=lum[i],s=0,n=0;
for(int a=-4;a<=4;a++)for(int k=-4;k<=4;k++){
double z=lum[i+a*w+k]-l;
double weight=1/(1+z*z/450.0+(a*a+k*k)/15.0);
s+=weight*z;n+=weight;}
double v=l+s/n;
double q= Math.Round(v/29)*29;
double L=0.42*l+.58*q;
double edge=Math.Max(Math.Abs(lum[i+1]-lum[i-1]),Math.Abs(lum[i+w]-lum[i-w]));
double line=sat((edge-28)/85)*.83;
double r=L+1.15*(c.R-l),g=L+1.13*(c.G-l),bl=L+1.18*(c.B-l);
Color tone=Color.FromArgb(clip(7+r*.99),clip(3+g*.98),clip(14+bl*.96));
tone=mix(tone,ink,line);
back=mix(back,tone,m);}
b.SetPixel(x,y,back);
}
b.Save(dest,ImageFormat.Png);
using(var v=new Bitmap(b,750,1000))v.Save(proof,ImageFormat.Jpeg);
}}}

