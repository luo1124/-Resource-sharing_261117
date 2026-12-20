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
int[,] pts={{530,55,531,34},{440,67,433,48},{550,230,554,233},{425,126,416,126},{573,167,582,167},{497,310,492,306},{390,340,379,340},{755,264,755,260},{696,355,693,356},{849,310,849,308},{892,390,892,390},{856,530,856,534},{582,495,579,498},{449,570,445,572},{637,674,637,682},{710,712,710,731},{242,715,229,724},{263,744,253,753},{345,596,335,598},{443,850,425,850},{437,990,422,997},{612,885,610,885},{539,1082,535,1099},{544,1245,540,1269},{340,1215,316,1242},{340,1330,317,1350},{795,1292,798,1311},{730,1159,731,1168},{561,1397,555,1414},{445,1179,435,1179},{465,1378,451,1402},{738,1385,739,1401}};
for(int y=351;y<=412;y++)for(int x=641;x<713;x++){
double cut=355+(x-665)*.24;
if(y<cut || (x>690 && y<361))continue;
double knee=412-(x-641)*.82;
Color c=mix(Color.White,Color.FromArgb(25,23,49),y-knee+.5);
f.SetPixel(x,y,mix(f.GetPixel(x,y),c,y-Math.Min(cut,361)+.5));}
for(int y=478;y<519;y++)for(int x=558;x<599;x++){
double u=(x-577.5)*.76-(y-498)*.65,v=(x-577.5)*.65+(y-498)*.76;
if(Math.Abs(u)>16.4||Math.Abs(v)>16.4)continue;
double t=sat(.5+u);
if(u*u+(v+8)*(v+8)<64)t=1;
if(u*u+(v-8)*(v-8)<64)t=0;
if(u*u+Math.Pow(Math.Abs(v)-8,2)<7)t=1-t;
f.SetPixel(x,y,mix(Color.FromArgb(24,21,47),Color.FromArgb(248,242,251),t));}
var pix=new Color[w*h];for(int y=0;y<h;y++)for(int x=0;x<w;x++)pix[x+y*w]=f.GetPixel(x,y);
for(int y=25;y<1420;y++)for(int x=200;x<940;x++){
double dx=0,dy=0,sum=0;
for(int j=0;j<pts.GetLength(0);j++){
double u=x-pts[j,0],v=y-pts[j,1],d=u*u+v*v+10;
double a=1/(d*Math.Sqrt(d));sum+=a;dx+=a*(pts[j,2]-pts[j,0]);dy+=a*(pts[j,3]-pts[j,1]);}
double X=x+dx/sum,Y=y+dy/sum;int i=(int)X+w*(int)Y;
if(i<2*w||i+2*w+1>=pix.Length)continue;
double fx=X-(int)X,fy=Y-(int)Y;
Color c=mix(mix(pix[i],pix[i+1],fx),mix(pix[i+w],pix[i+w+1],fx),fy);
int min=Math.Min(c.R,Math.Min(c.G,c.B));
if(min>=249)continue;
Color back=b.GetPixel(x,y);
double alpha=sat((250-min)/((y>750 || (x>750&&y>350))?198.0:24.0));
if((y<750&&x<750)|| (pix[i-2].G<248 && pix[i+2].G<248 && pix[i-2*w].G<248 && pix[i+2*w].G<248) || (y>1206 && y<1247 && x>514 && x<576))b.SetPixel(x,y,mix(back,c,sat((250-min)/24.0)));
else b.SetPixel(x,y,Color.FromArgb(clip(c.R-(255-back.R)*(1-alpha)),clip(c.G-(255-back.G)*(1-alpha)),clip(c.B-(255-back.B)*(1-alpha))));
}
b.Save(dest,ImageFormat.Png);
using(var v=new Bitmap(b,750,1000))v.Save(proof,ImageFormat.Jpeg);
}}}


