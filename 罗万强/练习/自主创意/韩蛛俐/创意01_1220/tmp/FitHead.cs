using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
public class FitHead{
static double sat(double a){return Math.Min(1,Math.Max(0,a));}
static double smooth(double a){a=sat(a);return a*a*(3-2*a);}
static int clip(double a){return (int)(255*sat(a/255)+.5);}
static Color mix(Color a,Color b,double t){return Color.FromArgb(clip(a.R+(b.R-a.R)*t),clip(a.G+(b.G-a.G)*t),clip(a.B+(b.B-a.B)*t));}
static double bg(Color c){return smooth((Math.Min(c.R-212,Math.Min(c.G-145,c.B-172)))/28.0);}
static double lim(double x){
int[] xs={0,170,210,245,280,330,380,445,490,540,580,610,630,650,695,740,840};
int[] ys={740,853,910,961,1045,1071,1078,1082,1066,1036,997,966,953,898,843,811,740};
for(int k=1;k<xs.Length;k++)if(x<=xs[k])return ys[k-1]+(x-xs[k-1])*(ys[k]-ys[k-1])/(xs[k]-xs[k-1]);return 0;}
public static void Combine(string raw,string orig,string dest,string check,string proof,string reference,string overlay){
using(var a=new Bitmap(raw))using(var b=new Bitmap(orig))using(var pre=new Bitmap(840,1080))using(var post=new Bitmap(840,1080))using(var c=new Bitmap(210,270))using(var r=new Bitmap(reference)){
using(var g=Graphics.FromImage(pre)){g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.DrawImage(a,0,0,840,1080);}
for(int y=0;y<1080;y++)for(int x=0;x<840;x++){
double u=x,v=y;
double s=smooth((y-899.0)/118);
u+=s*(x>450?13*smooth((x-450)/95.0):-5);
v+=s*(-3);
if(x>560&&x<680&&y>899){v-=smooth((y-899.0)/38)*smooth((x-560.0)/28)*smooth((680.0-x)/40)*12;}
int X=(int)Math.Max(0,Math.Min(838,u)),Y=(int)Math.Max(0,Math.Min(1078,v));
Color d=mix(mix(pre.GetPixel(X,Y),pre.GetPixel(X+1,Y),sat(u-X)),mix(pre.GetPixel(X,Y+1),pre.GetPixel(X+1,Y+1),sat(u-X)),sat(v-Y));
post.SetPixel(x,y,d);}
using(var g=Graphics.FromImage(c)){g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.DrawImage(post,0,0,210,270);}
int count=0;
for(int j=0;j<270;j++)for(int i=0;i<210;i++){
double x=i*4+1.5,y=j*4+1.5;
double t=smooth((lim(x)-y)/29)*smooth((x-66)/40)*smooth((800-x)/40)*smooth((y-21)/35);
if(t==0)continue;
var origColor=b.GetPixel(390+i,35+j);var next=c.GetPixel(i,j);

if((y<570 || x<319 && y<964 || x>649 && y<900 || x>570 && y>=856 && y<913) && (x<280 || x>650 || y>691 || y<570)){
double q=bg(next);
if(q>0){
var baseColor=mix(b.GetPixel(390,35+j),b.GetPixel(599,35+Math.Min(j,202)),i/209.0);
var mid=Color.FromArgb(255,clip(baseColor.G+5),clip(baseColor.B+1));
next=mix(next,mid,q);
if(y<450) t*=1-q*bg(origColor);
}}

if(t==0)continue;
b.SetPixel(390+i,35+j,mix(origColor,next,t));count++;}
Console.WriteLine(count+" / "+b.Width+" x "+b.Height);
b.Save(dest,ImageFormat.Png);
using(var crop=b.Clone(new Rectangle(390,35,210,270),b.PixelFormat))using(var z=new Bitmap(crop,840,1080)){
z.Save(check,ImageFormat.Png);
for(int y=0;y<1080;y++)for(int x=0;x<840;x++)z.SetPixel(x,y,mix(z.GetPixel(x,y),r.GetPixel(x,y),.5));
z.Save(overlay,ImageFormat.Png);}
using(var g=new Bitmap(b,750,1000))g.Save(proof,ImageFormat.Png);
}}}



