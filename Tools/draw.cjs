// Rebuild the crayon artwork with node Tools/draw.cjs. No packages needed.
// Wax line drawing tools. Coordinates in logical pixels, rendered at 2x for the game.
function paper(width,height,s=1,seed=9) {
 let w=width*s,h=height*s,buf=new Uint8Array(w*h*4);
 let ink='272939',blue='2661ad',red='d93832',pink='f58384',green='469749',lime='a5d653',yellow='ffbc31',white='fff7df',orange='ee732b',brown='87443c',purple='884191';
 let rnd=()=>((seed=Math.imul(seed,1664525)+1013904223>>>0)/4294967296);
 let jitter=(v)=>v*(rnd()*2-1);
 let colors={};
 function rgb(c) { return colors[c]||(colors[c]=[0,2,4].map(i=>parseInt(c.slice(i,i+2),16)))}
 function pixel(x,y,c,a) {
  if(x<0||y<0||x>=w||y>=h||a<=0)return;
  let i=(y*w+x)*4,t=buf[i+3]/255*(1-a),v=t+a;
  for(let k=0;k<3;k++)buf[i+k]=(c[k]*a+buf[i+k]*t)/v;
  buf[i+3]=v*255;
 }
 function stroke(points,c=ink,d=5,rough=1) {
  let color=rgb(c);
  for(let i=2;i<points.length;i+=2) {
   let X=points[i-2],Y=points[i-1],u=points[i]-X,v=points[i+1]-Y;
   let N=Math.max(1,Math.ceil(Math.hypot(u,v)/9));
   let x=X*s,y=Y*s;
   for(let k=1;k<=N;k++){
    let nx=s*(X+u*k/N+jitter(rough*.95)),ny=s*(Y+v*k/N+jitter(rough*.95));
    let r=s*(d*.51+jitter(.45*rough)),dx=nx-x,dy=ny-y;
    for(let a=Math.floor(Math.min(x,nx)-r-1);a<=Math.max(x,nx)+r+1;a++)
    for(let b=Math.floor(Math.min(y,ny)-r-1);b<=Math.max(y,ny)+r+1;b++){
     let t=Math.max(0,Math.min(1,((a-x)*dx+(b-y)*dy)/(dx*dx+dy*dy||1)));
     let dist=Math.hypot(a-x-t*dx,b-y-t*dy);
     if(dist<=r+jitter(.75*rough*s))pixel(a,b,color,(rnd()<.085?.27:.87)+jitter(.11));
    }
    x=nx;y=ny;
   }
  }
 }
 function polygon(p,fill,outline=ink,d=5){
  let n=p.length;
  if(fill){
   let col=rgb(fill);
   for(let y=0;y<h;y++){
    let hits=[];
    for(let j=n-2,i=0;i<n;j=i,i+=2){
     let a=p[i+1]*s,b=p[j+1]*s;
     if((a<=y)!=(b<=y))hits.push(s*(p[i]+(p[j]-p[i])*(y-a)/(b-a)));
    }
    hits.sort((a,b)=>a-b);
    for(let i=1;i<hits.length;i+=2){
     for(let x=Math.ceil(hits[i-1]);x<=hits[i];x++){
      let stripe=Math.sin((x*.68+y*1.3+Math.sin(x*.03)*4)/s);
      let op=fill===white?1: Math.min(1,.86+jitter(.14)+.08*stripe);
      pixel(x,y,col,rnd()<.046&&fill!==white?op*.33:op);
     }
    }
   }
  }
  if(outline)stroke(p.concat(p.slice(0,2)),outline,d);
 }
 function oval(x,y,a,b,c,line=ink,d=5,angle=0){
  let p=[];
  for(let j=0;j<24;j++){
   let t=Math.PI*j/12,u=a*Math.cos(t),v=b*Math.sin(t);
   p.push(x+u*Math.cos(angle)-v*Math.sin(angle),y+v*Math.cos(angle)+u*Math.sin(angle))
  }
  polygon(p,c,line,d);
 }
 function star(x,y,r,c=yellow,line=ink,num=5){
  let p=[];
  for(let i=0;i<num*2;i++){
   let t=i*Math.PI/num-1.7;
   let a=r*(i%2?.46:1);
   p.push(x+a*Math.cos(t),y+a*Math.sin(t));
  }polygon(p,c,line,3)
 }
 const alphabet={
 A:'0,10 3,0 5,0 8,10/1,6 7,6',B:'0,10 0,0 5,0 7,1 7,3 5,5 0,5/5,5 8,6 8,9 5,10 0,10',
 C:'8,1 5,0 2,1 0,4 1,8 3,10 7,10 8,9',D:'0,0 0,10 5,10 8,7 8,3 5,0 0,0',
 E:'8,0 0,0 0,10 8,10/0,5 6,5',F:'0,10 0,0 8,0/0,5 6,5',G:'8,1 4,0 1,2 0,6 2,10 8,10 8,5 5,5',
 H:'0,0 0,10/8,0 8,10/0,5 8,5',I:'1,0 7,0/4,0 4,10/1,10 7,10',
 J:'1,0 8,0 7,8 5,10 2,10 0,7',K:'0,0 0,10/8,0 0,6/3,4 8,10',L:'0,0 0,10 8,10',
 M:'0,10 0,0 4,6 8,0 8,10',N:'0,10 0,0 8,10 8,0',O:'4,0 1,1 0,5 1,9 5,10 8,8 8,3 6,0 4,0',
 P:'0,10 0,0 6,0 8,2 7,5 0,6',Q:'4,0 1,1 0,5 1,9 5,10 8,8 8,3 6,0 4,0/5,7 9,11',
 R:'0,10 0,0 5,0 8,2 7,5 0,5/4,5 8,10',S:'8,1 5,0 1,1 0,4 7,6 8,8 6,10 1,10 0,9',
 T:'0,0 8,0/4,0 4,10',U:'0,0 0,8 2,10 6,10 8,8 8,0',V:'0,0 4,10 8,0',W:'0,0 1,10 4,5 7,10 8,0',
 X:'0,0 8,10/8,0 0,10',Y:'0,0 4,5 8,0/4,5 4,10',Z:'0,0 8,0 0,10 8,10',
 '!':'4,0 4,6/4,10 4,10','?':'0,2 2,0 7,0 8,3 4,6/4,10 4,10'
 };
 function title(word,x,y,size,c,chunk=false,tilt=0){
  let paths=[],f=size/10;
  for(let letter of word){
   let a=jitter(.13),Y=y+jitter(f*.6);
   if(alphabet[letter])for(let path of alphabet[letter].split('/')){
    let p=[];
    for(let pair of path.split(' ')){
     let [u,v]=pair.split(',').map(Number);
     p.push(x+f*(u-a*v),Y+f*(v+a*u));
    }
    paths.push(p)
   }
   x+=11.8*f;y+=tilt;
  }
  if(chunk){
   for(let p of paths)stroke(p.map((v,i)=>v+f*(i%2?1.05:.28)),ink,f*3.7,1.1);
   for(let p of paths)stroke(p,ink,3.75*f,1.3);
   for(let p of paths)stroke(p,white,2.95*f);
  }
  for(let p of paths)stroke(p,c,f*(chunk?2.6:1.28),.85);
 }
 function paste(img,left,top,width,height){
  for(let y=0;y<height*s;y++)for(let x=0;x<width*s;x++){
   let j=(Math.floor(y/(height*s)*img.h)*img.w+Math.floor(x/(width*s)*img.w))*4;
   if(img.buf[j+3])pixel(Math.floor(left*s)+x,Math.floor(top*s)+y,img.buf.subarray(j,j+3),img.buf[j+3]/255)
  }
 }
 return {w,h,buf,rnd,stroke,polygon,oval,star,title,paste,ink,blue,red,pink,green,lime,yellow,white,orange,brown,purple}
}


// Draw every exposure separately. 0/1 breathing, 2 cocked, 3 blast, 4 bonk, 5 guard.
function diner(id,pose=0,s=1){
 let page=paper(320,320,s,118+id*77+pose);
 const {stroke:l,polygon:p,oval:o,star,title,ink:k,blue,red,pink,green,lime,yellow:g,white:w,orange,brown,purple}=page;
 let flash=pose===4, gas=pose===3, prep=pose===2, guard=pose===5;
 let shade=[lime,red,blue,orange,purple,'7543b9','0e9b8a',red][id];
 let skin=['c67b4a','ffbc80','985030','ffc692','f7c393','d28446','cb753f','ffb887'][id];
 let hair=[k,brown,k,brown,'ebe7df',k,k,'f4eee3'][id];
 let x=155+(gas?-37:flash?-26:prep?27:0),y=115+(pose===1?4:prep?25:gas?-8:0);
 // Shoes and bendy knees
 for(let side of [-1,1]){
  let toe=158+side*(prep?73:58)+(gas?16:0);
  let knee=toe+(gas?20:side*7);
  l([159+side*31,224,knee,248,toe,275],k,24);
  l([toe,266,toe,281],w,14);
  l([toe-6,270,toe+6,270],red,3);
  p([toe-14,274,toe+8,274,toe+18,281,toe+30,282,toe+35,295,toe-16,295],red);
  l([toe-16,296,toe+33,296],k,9);l([toe-15,295,toe+31,295],w,4);
  l([toe+3,280,toe+9,275],w,3);
 }
 // Shirt and collar
 let hip=gas?193:159;
 o(hip,219,id===7?82:63,28,blue);
 p([x-44,y+43,x+31,y+35,hip+60,186,hip+72,222,hip+20,231,hip-71,224,x-60,y+79],shade);
 if(id===7||id===1){
  for(let i=0;i<3;i++)l([hip-35+i*31,174,hip-28+i*31,223],w,3)
  l([hip-58,199,hip+57,201],w,4);
 }
 star(hip+17,198,22,g,k);
 // Big head, ears, fringe
 if(id===2||id===6) o(x-43,y-23,56,68,hair);
 if(id===0||id===5) for(let i=0;i<6;i++)o(x-66+i*19,y-32-14*Math.sin(i*.6),24,27,hair,k,3);
 o(x,y,69,59,skin,k,6);
 o(x-60,y+9,17,19,skin);
 l([x-67,y+9,x-60,y+5,x-56,y+14],brown,3);
 o(x+58,y+11,17,12,skin,k,4);
 if(id===0){
  for(let i=0;i<6;i++)o(x-51+i*18,y-43-17*Math.sin(i*.61),17,15,k,null);
  p([x-62,y-30,x-100,y-56,x-90,y-31,x-115,y-20,x-62,y-14],red,k,4);
  p([x-72,y-37,x+57,y-47,x+64,y-30,x-67,y-18],red,k,4);
  l([x-55,y-32,x+50,y-40],w,3);
 }
 if(id===1){
  o(x,y-52,72,23,g);
  o(x,y-60,62,13,red,k,4);
  l([x-51,y-58,x-34,y-66,x-13,y-56,x+7,y-66,x+29,y-56,x+45,y-62],g,5)
 }
 if(id===2){
  p([x-59,y-28,x-38,y-80,x+22,y-81,x+53,y-36],w);
  l([x-44,y-66,x+28,y-68],red,6);
  o(x+15,y-38,63,9,blue,k,4)
 }
 if(id===3||id===5){
  let col=id===5?purple:brown;
  p([x-54,y-40,x-36,y-83,x+1,y-71,x+36,y-86,x+54,y-41],col);
  o(x,y-41,92,13,col,k,5,-.08);
  star(x+4,y-54,14,g,k)
 }
 if(id===4){
  p([x-49,y-24,x-57,y-62,x+44,y-67,x+52,y-35],w);
  for(let i=0;i<3;i++)o(x-40+i*38,y-64-(i===1?9:0),26,20,w,k,4)
 }
 if(id===6){o(x-37,y-60,39,33,hair);for(let i=0;i<5;i++)o(x-55+13*Math.cos(i*1.25),y-47+13*Math.sin(i*1.25),10,10,pink,k,3);o(x-55,y-47,8,8,g,k,3)}
 if(id===7){
  p([x-55,y-31,x-70,y-84,x-24,y-59,x-2,y-95,x+23,y-65,x+55,y-86,x+47,y-38],g,k,6);
  o(x,y-56,9,10,red,k,3);
  l([x-49,y-42,x+41,y-48],orange,4)
 }
 // Eyes and reactions
 if(id===5||id===6)p([x-25,y-22,x+68,y-26,x+62,y+4,x-29,y+8],k);
 for(let j=0;j<2;j++){
  let a=x-1+39*j,b=y-5;
  o(a,b,18,20,w,k,4);
  if(flash){l([a-7,b-7,a+7,b+7],k,4);l([a+7,b-7,a-7,b+7],k,4)}
  else if(gas||prep||guard)l([a-8,b-6,a+8,b,a-8,b+5],k,5);
  else o(a+7,b+1,4,8,k,null);
  if(!flash)l([a-16,b-25+13*j,a+13,b-14-12*j],k,6);
 }
 l([x-28,y+12,x-35,y+20,x-22,y+13,x-26,y+22,x-14,y+13],red,3)
 if(flash||prep)o(x+25,y+33,9,10,k);
 else if(gas){o(x+24,y+33,21,15,k);o(x+23,y+41,12,6,pink,null)}
 else {
  p([x-2,y+25,x+19,y+30,x+49,y+19,x+44,y+34,x+24,y+43,x+6,y+39],w,k,4);
  l([x+21,y+32,x+22,y+40],k,3)
 }
 if(id===1||id===7||id===3){
  o(x+2,y+21,25,10,hair,k,4,-.24);o(x+45,y+19,20,9,hair,k,4,.25)
 }
 // Hands
 for(let side of [-1,1]){
  let ax=x+side*49,ay=y+68;
  let hx=x+side*80,hy=ay-10+(pose===1?7:0);
  if(guard){hx=x+(side>0?97:51);hy=y+22}
  if(flash||gas){hx=x+side*87;hy=y-23}
  if(prep){hx=x+side*65;hy=y+65}
  let arm=[ax,ay,x+side*74,ay+14,hx,hy];
  l(arm,k,23);l(arm,skin,13);
  o(hx,hy,19,18,skin,k,5);
  l([hx-10,hy-11,hx-8,hy-4],brown,3);
  l([hx-1,hy-14,hx,hy-6],brown,3)
 }
 if(flash){star(35,43,21,g);star(214,32,17,g)}
 if(gas||prep){l([x+73,y-38,x+88,y-61],red,5);l([x+83,y-32,x+108,y-41],red,4)}
 return page;
}

// Small margin doodles for the order cards, snacks and map
function icon(i,s=1,seed=77){
 let page=paper(140,112,s,seed+i);
 let {stroke:l,polygon:p,oval:o,star,title,ink:k,blue:b,red:r,pink,green,lime,yellow:g,white:w,orange,brown,purple}=page;
 let bean=(x,y,c=r)=>{o(x,y,20,13,c,k,4,-.55);l([x-10,y+1,x-4,y-5,x,y-5],w,3)};
 let cloud=(x,y,c=lime)=>{
 p([x-52,y+19,x-24,y+1,x-27,y-10,x-17,y-19,x-3,y-19,x+3,y-31,x+19,y-35,x+32,y-29,x+35,y-15,x+47,y-11,x+52,y+4,x+46,y+15,x+36,y+17,x+29,y+28,x+15,y+31,x+1,y+25,x-7,y+15,x-23,y+13],c,k,4);
 l([x+4,y+5,x+8,y-7,x+20,y-9,x+26,y-2,x+19,y+6],green,3);
 };
 let cup=(color)=>{p([44,35,95,35,89,94,50,94],color,k,4);l([60,42,64,87],w,5);l([80,42,77,87],w,5)};
 switch(i){
 case 0:cloud(68,53);l([15,55,29,46],green,4);l([22,85,38,79],green,4);break;
 case 1:l([51,63,45,40,48,22,62,15,79,15,93,29,93,44,86,65],k,13);
 l([51,63,45,40,48,22,62,15,79,15,93,29,93,44,86,65],b,6);o(50,73,12,20,b);o(88,73,12,20,b);break;
 case 2:bean(39,67);bean(76,33,brown);bean(94,78);break;
 case 3:p([42,14,100,21,95,99,35,90],purple);o(70,34,9,9,w);o(68,67,19,18,w);o(68,67,7,7,k);
 l([110,42,120,59,110,80],purple,5);l([29,42,18,57,23,78],purple,4);break;
 case 4:l([72,75,72,94,49,97,91,97],k,8);o(71,49,37,37,w);for(let j=0;j<4;j++)o(71+19*Math.cos(j*1.57),49+19*Math.sin(j*1.57),8,15,b,k,3,j*1.57+.4);o(71,49,7,7,g);break;
 case 5:cloud(64,43,green);cloud(73,67);break;
 case 6:p([38,82,65,36,78,30,86,15,102,23,92,43,91,55,66,99],r);l([85,14,105,25],green,9);star(66,65,17,g,k);break;
 case 7:for(let j=0;j<4;j++)o(70-j*2,24+j*19,44-j*10,12,orange,k,4,-.15);l([100,63,115,51,109,78],r,4);break;
 case 8:o(97,61,20,23,w);cup(brown);for(let j=0;j<3;j++)o(53+j*18,30-j%2*8,15,12,w,k,4);break;
 case 9:l([25,63,115,63],k,10);p([34,56,106,56,98,92,43,92],r);o(69,53,42,9,g);o(69,44,10,6,k);l([50,36,44,26,50,15],brown,4);l([88,35,83,24,88,14],brown,4);break;
 case 10:case 20: // hot dog
 o(71,58,57,24,g,k,4,-.42);o(69,53,60,13,r,k,4,-.42);
 l([24,72,34,59,52,65,63,45,80,49,93,31,109,35],g,5);break;
 case 11:l([76,37,82,13,103,10],b,6);cup(r);l([40,36,101,36],k,6);break;
 case 12:p([20,83,50,70,64,31,81,24,101,42,86,71,58,85],r);l([77,32,97,46,104,25,116,17],green,8);break;
 case 13:p([23,50,74,16,117,37,116,79,25,95],g);l([26,52,116,37],k,4);o(48,70,9,9,orange,k,3);o(89,56,6,6,orange,k,3);o(76,32,9,4,orange,k,3);break;
 case 14:p([35,27,104,27,102,91,34,91],r);o(70,28,34,11,w);bean(68,60,g);break;
 case 15:o(73,61,51,33,green);for(let j=0;j<4;j++)o(34+23*j,53-j%2*17,12,12,r,k,3);
 p([18,85,23,58,34,43,60,35,89,40,106,56,114,76],g);l([39,61,42,64],orange,6);l([79,51,83,56],orange,6);break;
 case 16:l([77,53,114,23],k,17);l([77,53,114,23],w,10);o(113,19,9,8,w,k,3);o(119,28,8,8,w,k,3);o(57,65,41,27,brown,k,5,-.6);l([32,64,45,50,55,47],orange,5);break;
 case 17:p([36,25,102,23,95,77,71,99,43,78],b);star(70,54,21,w,k);break;
 case 18:p([31,36,50,27,56,40,76,24,95,39,106,63,82,79,66,101,24,60],r);break;
 case 19:for(let j=0;j<3;j++)o(68,68-14*j,39,22,g,k,4);p([57,30,77,26,84,39,62,42],w,k,3);break;
 case 21:for(let j=0;j<7;j++)l([40+10*j,70,32+12*j,19+j%3*8],g,9);p([31,44,66,57,107,46,99,93,40,95],r);star(69,71,15,g,k);break;
 case 22:star(67,55,48,g);break;
 case 23:p([27,94,35,67,96,11,117,36,52,93],b);l([38,66,54,89],k,5);l([82,25,102,47],w,5);l([24,97,43,94],b,5);break;
 case 24:o(69,53,44,44,g,k,5);star(70,54,29,w);break;
 case 25:o(71,51,44,20,green,k,4,-.51);for(let j=0;j<5;j++)l([42+12*j,59-j*4,47+12*j,63-j*4],lime,5);break;
 case 26:o(70,53,45,35,w);o(69,50,23,22,g);l([60,45,70,37],w,4);break;
 case 27:p([22,31,109,43,113,81,28,87],pink);l([50,38,54,81],r,4);l([81,41,84,81],r,4);break;
 }
 return page
}
function logo(s=1){
 const a=paper(620,302,s,811);let {title,star,stroke,red,blue,yellow,ink}=a;
 star(55,82,29,yellow);star(562,49,37,yellow);
 title('TUMMY',108,42,72,red,true,-3);
 title('RUMBLE',52,164,77,blue,true,-4);
 stroke([87,281,249,268,546,260,390,275,493,275],red,6);
 return a
}
function mat(s=1){
 let a=paper(1440,810,s,321),{stroke:l,polygon:p,red,white:w,ink,blue,yellow,star}=a;
 for(let y=0;y<810;y+=36)for(let x=0;x<1440;x+=36){
 if(x>38&&x<1380&&y>38&&y<756)continue;
 p([x,y,x+36,y,x+36,y+36,x,y+36],((x+y)/36)%2?'fbada0':red,null)
 }
 p([34,31,1407,24,1418,789,30,782],'91312c',null);
 p([23,22,1411,18,1412,782,25,775],w,null);
 for(let y=20;y<780;y++)for(let x=26;x<1411;x++){
 let j=(y*s*a.w+x*s)*4;
 let n=a.rnd()**6*18+(a.rnd()>.999?60:0);
 for(let u=0;u<s;u++)for(let v=0;v<s;v++)for(let c=0;c<3;c++)a.buf[j+4*(v*a.w+u)+c]-=n
 }
 l([40,41,498,38,1395,34,1397,762,49,758,40,41],'d79573',2);
 return a
}
function poster(s=1){
 let a=paper(710,620,s,456);let {title,stroke:l,oval:o,star,red,green,blue,ink,orange,yellow,lime}=a;
 for(let i=0;i<9;i++){
 let t=i*.33;
 l([360+249*Math.cos(t),314-206*Math.sin(t),360+312*Math.cos(t),314-256*Math.sin(t)],i%2?orange:yellow,8)
 }
 o(332,481,296,24,null,'8f715c',3);
 for(let i=0;i<7;i++)l([123,486+i*4,235+i*27,488,533-i*9,479+i*6],'af9277',3);
 a.paste(diner(0,3,s),14,117,407,407);
 a.paste(icon(0,s),290,284,208,174);
 a.paste(icon(0,s,131),378,203,160,125);
 title('PRRRT!',372,163,29,green,false,-7);
 star(556,358,33,yellow);star(63,226,34,yellow);
 a.paste(icon(10,s),34,15,148,128);a.paste(icon(21,s),534,37,133,123);
 a.paste(icon(2,s),566,211,101,86);
 l([301,573,355,560,401,546,445,498,407,513,444,498,443,530],blue,4);
 title('YOU DID THIS',57,571,16,blue,false,-1);
 return a
}

// Key poses of each child's imaginary invention. t=0 is the card, 1..6 are action.
function gag(i,t=0,s=1){
 let page=paper(200,160,s,991+i+t*37);
 const {stroke:l,polygon:p,oval:o,star,title,ink:k,blue:b,red:r,pink,green,lime,yellow:g,white:w,orange,brown,purple}=page;
 let f=t/6,d=Math.sin(f*Math.PI),a=t%2*2-1;
 function eyes(x,y,dist=19){
  for(let j of [-1,1]){o(x+dist*j,y,11,13,w,k,3);o(x+dist*j+4,y+t%2,4,6,k,null)}
 }
 function small(j,x,y,size){page.paste(icon(j,s,13+t*31),x,y,size,size*.8)}
 function burst(x,y,n=6){for(let j=0;j<n;j++){let u=j*6.28/n+f*.8;l([x+41*Math.cos(u),y+41*Math.sin(u),x+(50+12*d)*Math.cos(u),y+(50+12*d)*Math.sin(u)],j%2?r:g,5)}}
 function hoof(x,y){o(x,y,13,8,brown,k,3)}
 switch(i){
 case 0:{ // collapsible party horn and confetti
 let z=113+21*d;
 for(let j=0;j<11;j++){
 let u=(j*41)%51+9;let y=23+(j*19)%108;
 l([z+u,y,z+u+4+a*3,y+(j%2?7:-7)], [r,g,b,green][j%4],4)
 }
 p([19,79,80,60,z,33,z,115,80,99,18,100],orange);
 o(z,74,14,41,g);o(z+3,74,7,27,brown,k,3);
 for(let j=0;j<3;j++)l([38+15*j,78-j*4,47+15*j,96],w,6);
 star(84,85,15,g,k);l([27,101,29,114,14,119,21,129,36,130],purple,6);break}
 case 1:{// armor elephant swings its trunk
 let h=100-13*d;
 for(let j=0;j<3;j++)p([41+j*31,h,43+j*31,h+29+a*4,65+j*31,h+29+a*4,65+j*31,h],b);
 o(79,h-17,54,36,'a5b9da');p([30,h-31,63,h-61,107,h-51,107,h+1,37,h+3],b);
 star(68,h-24,20,g,k);
 o(127,h-21,33,31,'a5b9da');o(104,h-22,19,25,'9fbce2');
 let trunk=[150,h-12,157,h+12,174,h+15-26*d,184,h+1-55*d];
 l(trunk,k,21);l(trunk,'a5b9da',12);
 o(140,h-22,5,7,k);p([92,h-41,110,h-69,143,h-67,165,h-39],b);
 l([114,h-57,139,h-57],w,4);l([119,h-66,113,h-81,144,h-86],r,7);break}
 case 2:small(0,20+f*25,30-d*22,146);eyes(110+f*25,85-d*22,13);break;
 case 3:{ // Roller rex
 for(let j=0;j<2;j++){let x=70+j*53,h=119+a*6*(1-j*2);
 l([x,97,x,h,x+20,h],k,15);
 for(let q of [0,19])o(x+q,h+10,7,7,g,k,3)}
 p([13,70,53,89,90,40,126,37,126,93,111,113,65,112,40,105],green);
 p([77,52,97,17,158,23,177,57,128,60,166,67+18*d,153,81+13*d,111,70,83,72],lime);
 o(116,38,6,5,k);l([124,60,132,70,139,62],w,4);l([49,56,29,43],b,4);break}
 case 4:{for(let j=0;j<3;j++){let x=66+j%2*69,y=110-44*Math.floor(j/2)-d*(j+1)*10;
 if(j==2)x=99;
 o(x,y,46,22,j===2?pink:'a7bef8',k,4,.12*a*(j-1));l([x-30,y-6,x-24,y],w,3)}
 l([100,51-20*d,97,14],k,5);p([99,12,136,21,101,32],r,k,3);break}
 case 5:small(0,57,10,139);small(12,4,49,125);for(let j=0;j<3;j++)l([113+j*17,44,118+j*17,24-j*4-11*d],orange,5);break;
 case 6:o(104,72+24*d,56,55,g);o(81,53+24*d,15,13,orange,k,3);o(132,95+24*d,9,10,orange,k,3);eyes(114,63+24*d);star(32,66+23*f,20,r);star(162,23+66*f,16,b);break;
 case 7:{o(98,116,76,14,lime);o(83,75,51,49,purple);o(83,75,36,33,'8ed9f0');l([60+25*f,85,81+25*f,55],w,7);l([140,109,144,72,167,111,169,76],green,8);eyes(156,68,14);break}
 case 8:small(0,69,7-d*8,132);p([21,82,74,85,114,48,110,112,24,101],g);l([40,97,51,129,88,120,79,84],orange,8);l([139,60,134,27,166,19,168,48],k,5);o(130,61,8,6,k);o(163,50,8,6,k);break;
 case 9:for(let j=0;j<8;j++){let z=1.2+j*.55+f*.3;let end=[100+74*Math.cos(z),86+61*Math.sin(z)];l([100,83,...end,end[0]-10*a,end[1]+6],k,16);l([100,83,...end,end[0]-10*a,end[1]+6],j%2?pink:r,9)}
 o(98,68,43,46,pink);eyes(98,64);o(101,86,9,7,k);break;
 case 10: o(95,67,36,46,null,k,11);o(95,67,36,46,null,brown,5);p([43,58,153,58,169,126,27,126],purple);l([40,60,100,94,152,60],k,4);o(97,91,12,10,g);star(113,37-12*d,20,g);small(12,90-34*d,11,64);break;
 case 11:o(98,79,75,34,null,b,4,f-.4);small(2,33,24-13*d,140);star(152,48+38*f,16,g);star(30,106-40*f,12,pink);break;
 case 12:for(let x of [44,154]){l([x,61,x,93,94,126],r,11);p([x,75,x-23,52,x-17,23,x,44+d*19,x+24,25,x+24,55],r)}
 o(98,93,52,30,r);eyes(100,68);l([84,104,101,109,114,100],k,4);break;
 case 13:small(1,24,16,150);for(let j of [0,1]){let x=26+j*140;l([x,58,x+10*a,81-24*d,x-4,106],green,5)}break;
 case 14: for(let j=0;j<4;j++){let line=[];for(let z=0;z<14;z++){let u=z*Math.PI/13;line.push(99+Math.cos(u)*(81-j*11),106-Math.sin(u)*(80-j*10)-8*d)}l(line,[r,g,green,b][j],12)}
 small(0,1,70,87);small(0,113,75,85);break;
 case 15:p([82,58,125,58,160,145,46,145],lime,null);o(97,48,36,31,'91dcee');o(99,59,75,19,purple);for(let j=0;j<5;j++)o(52+j*23,59,6,6,(t+j)%2?g:w,k,2);
 {let y=117-39*f;o(107,y,34,18,w);o(91,y,10,10,k);o(127,y-5,19,19,w);eyes(130,y-10,8);o(131,y+1,12,6,pink,k,3);hoof(87,y+16);hoof(117,y+16)}break;
 case 16: o(92,95,40,38,w);eyes(93,92);p([41,76,99,11,144,79],orange);l([70,48,114,49],w,10);l([32,76,153,79],k,6);l([141,117,164,57-29*d],brown,6);star(164,51-29*d,19,g);break;
 case 17:burst(99,81);o(100,80,59,52,k);for(let j=0;j<3;j++)o(102,81,61-13*j,28-j*6,null,[lime,purple,w][j],5,f*3+j*.34);small(0,46+40*f,33,94-56*f);break;
 }
 return page;
}

// Hand drawn paper table props.
function slip(i,s=1){
 let a=paper(240,298,s,431+i),{stroke:l,polygon:p,oval:o,ink:k,blue,red,green,white,yellow}=a;
 let c=[red,blue,green][i];
 p([12,12,232,11,237,292,14,294],'bdae93',null);
 let pts=[6,8,229,6,230,279];
 for(let j=0;j<22;j++)pts.push(225-j*10,282-(j%2)*6);
 p(pts,'fffdfa',k,3);
 for(let j=0;j<3;j++)l([10,209+j*27,227,207+j*27],'b4cfdf',1.3);
 l([32,43,34,276],'efb2a8',1.4);
 p([9,12,227,9,227,45,9,47],c,null);
 for(let j=0;j<7;j++)o(29+j*29,8,4,5,white,k,1.5);
 return a
}
function ring(i,s=1){
 let a=paper(340,110,s,147+i),{stroke:l,oval:o,red,blue,green,yellow,ink}=a;
 if(i===0)o(170,55,161,44,yellow,ink,5,-.022);
 else{
 let c=[ink,red,blue,green][i];o(171,55,160,41,null,c,4,-.037);o(166,57,157,43,null,c,2,.013);
 l([239,17,262,13,307,19],c,3)
 }
 return a;
}
function road(s=1){
 let a=paper(1330,488,s,91),{stroke:l,polygon:p,oval:o,star,title,red,blue,green,yellow,ink,brown,lime}=a;
 // A pretend fold, wiggly shoreline and a volcano in the margins
 let dots=(x,y,u,v,c)=>{
 let n=Math.ceil(Math.hypot(u-x,v-y)/20);
 for(let j=0;j<n;j++){let t=j/n,b=(j+.49)/n;
 l([x+t*(u-x),y+t*(v-y)+Math.sin(t*6)*8,x+b*(u-x),y+b*(v-y)+Math.sin(b*6)*8],c,3)}
 };
 for(let j=0;j<5;j++)for(let i=0;i<2;i++)for(let z=0;z<(j===4?1:2);z++)
 dots(112+j*219,126+i*218,331+j*219,(j===4?235:126+z*218),'a78d73');
 for(let j=0;j<4;j++)for(let z=0;z<2;z++){
 let y=59+z*346,x=218+219*j;
 l([x,y,x,y+25],brown,5);
 p([x-16,y+9,x,y-18,x+17,y+10],green,ink,2)
 }
 for(let j=0;j<3;j++){
 let v=[];for(let q=0;q<26;q++)v.push(1031+q*10,418+j*11+Math.sin(q*.72)*5);
 l(v,blue,3)
 }
 p([1100,90,1152,30,1191,32,1262,94],brown,ink,4);
 l([1147,35,1158,55,1172,39,1184,62,1192,36],red,7);l([1161,22,1156,10],red,3);l([1181,24,1192,7],red,4);
 star(52,228,19,yellow);star(1291,173,17,yellow);
 return a
}
function tag(str,s=1){
 let a=paper(52+str.length*39,75,s);a.title(str,26,21,33,a.ink);return a
}
function assets(emit) {
 emit('Mat',mat());emit('Logo',logo(2));emit('Poster',poster(2));emit('Road',road());
 for(let i=0;i<3;i++)emit('Slip'+i,slip(i,2));
 for(let i=0;i<4;i++)emit('Ring'+i,ring(i,2));
 for(let i=0;i<28;i++)emit('Icon'+i,icon(i,2));
 for(let i=0;i<8;i++){
  let page=paper(960,640);
  for(let j=0;j<6;j++)page.paste(diner(i,j),j%3*320,Math.floor(j/3)*320,320,320);
  emit('Kid'+i,page)
 }
 for(let i=0;i<18;i++){
  let page=paper(800,320);
  for(let j=0;j<7;j++)page.paste(gag(i,j),j%4*200,Math.floor(j/4)*160,200,160);
  emit('Gag'+i,page)
 }
 for(let word of ['NEW RUN','CONTINUE','SETTINGS','HOW TO PLAY','THE MAP','ONE UP!','AND ALSO','PICK ONE','YOU WIN!','OH NO!','THE END','PAUSED','YOUR DECK','WELL I HAVE','SNACK TIME','YOUR TURN','YOUR MOVE'])emit(word.replace(/[^A-Z]/g,''),tag(word,2));
}

const fs=require('node:fs'),zlib=require('node:zlib');
const dir=require('node:path').join(__dirname,'../Assets/Resources/Crayon/');
fs.mkdirSync(dir,{recursive:true});
function png({buf,w,h}) {
 const be=v=>{const n=Buffer.alloc(4);n.writeUInt32BE(v>>>0);return n};
 function chunk(tag,data){
  let b=Buffer.concat([Buffer.from(tag),data]),v=-1;
  for(const c of b){v^=c;for(let j=0;j<8;j++)v=(v>>>1)^((v&1)*0xedb88320)}
  return Buffer.concat([be(data.length),b,be(~v)])
 }
 let lines=Buffer.alloc(h*(w*4+1));
 for(let y=0;y<h;y++)lines.set(buf.subarray(y*w*4,(y+1)*w*4),y*(w*4+1)+1);
 return Buffer.concat([Buffer.from([137,80,78,71,13,10,26,10]),chunk('IHDR',Buffer.concat([be(w),be(h),Buffer.from([8,6,0,0,0])])),chunk('IDAT',zlib.deflateSync(lines)),chunk('IEND',Buffer.alloc(0))])
}
assets((name,image)=>fs.writeFileSync(dir+name+'.png',png(image)));

// Avoid resizing NPOT atlases or introducing compression halos in the paper.
const files=[dir.slice(0,-1), ...fs.readdirSync(dir).filter(f=>f.endsWith('.png')).map(f=>dir+f)];
for (const file of files) {
 if(fs.existsSync(file+'.meta'))continue;
 const guid=require('node:crypto').createHash('md5').update('tummy-rumble/crayon/'+require('node:path').basename(file)).digest('hex');
 const settings=file.endsWith('.png') ? `TextureImporter:
  serializedVersion: 12
  mipmaps:
    enableMipMap: 0
  textureSettings:
    serializedVersion: 2
    filterMode: 1
    wrapU: 1
    wrapV: 1
    wrapW: 1
  nPOTScale: 0
  alphaIsTransparency: 1
  maxTextureSize: 2048
  textureType: 0
  platformSettings:
  - serializedVersion: 3
    buildTarget: DefaultTexturePlatform
    maxTextureSize: 2048
    textureFormat: -1
    textureCompression: 0
    overridden: 0
` : 'folderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n';
 fs.writeFileSync(file+'.meta','fileFormatVersion: 2\nguid: '+guid+'\n'+settings);
}
