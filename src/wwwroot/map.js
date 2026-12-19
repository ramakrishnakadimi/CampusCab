const map=L.map("map",{zoomControl:false,scrollWheelZoom:false,minZoom:9,maxZoom:16,zoomSnap:0.25,maxBounds:[[31.06,75.30],[31.52,76.06]]});
L.control.zoom({position:"bottomright"}).addTo(map);
map.attributionControl.addAttribution('<a href="https://www.openstreetmap.org/copyright">© OpenStreetMap contributors</a> · OSRM');
const overlay=L.layerGroup().addTo(map);
const roads=map.createPane('roads');
roads.style.zIndex=220;
roads.style.pointerEvents='none';
let timer,current;
async function drawRoads(){
 const data=await (await fetch('./roads.json')).json();
 const canvas=L.canvas({pane:'roads',padding:.2});
 for(const [types,color,weight] of [
  [['residential','unclassified'],'#fff',1.6],
  [['tertiary','secondary'],'#ffffff',3],
  [['trunk','primary'],'#f0c071',5],
  [['trunk','primary'],'#fff4cd',3]
 ]){
   L.polyline(types.flatMap(k=>data[k]||[]),{renderer:canvas,interactive:false,color,weight,opacity:1}).addTo(map)
 }
 for(const [name,y,x] of [['Jalandhar',31.321,75.561],['Phagwara',31.227,75.776],['Jalandhar Cantt',31.288,75.628],['Model Town',31.300,75.573],['Chaheru',31.251,75.676],['Hardaspur',31.280,75.733],['Khajurla',31.266,75.66]]){
  L.marker([y,x],{pane:'roads',interactive:false,keyboard:false,icon:L.divIcon({className:'place',iconSize:[120,18],html:name})}).addTo(map)
 }
}
map.whenReady(()=>drawRoads().catch(()=>document.querySelector('#map').classList.add('offline')));
function icon(text,end){
 return L.divIcon({className:'point',iconSize:[38,42],iconAnchor:[19,40],html:'<div class="pin '+(end?'end':'')+'"><span>'+text+'</span></div>'})
}
function fit(){
 if(!current)return;
 map.invalidateSize({pan:false});
 const mobile=map.getSize().y<400;
 map.fitBounds(current.getBounds(),{paddingTopLeft:[mobile?74:96,mobile?87:115],paddingBottomRight:[mobile?74:96,mobile?33:75],maxZoom:14,animate:false})
}
window.routeView=(path,a,b)=>{
 overlay.clearLayers();
 L.polyline(path,{color:'white',weight:10}).addTo(overlay);
 current=L.polyline(path,{color:'#4936d8',weight:6}).addTo(overlay);
 for(const [p,n,i] of [[path[0],a,0],[path.at(-1),b,1]]){
  L.marker(p,{icon:icon(i?'B':'A',i),title:n}).addTo(overlay).bindTooltip(n,{permanent:true,direction:'top',offset:[0,-46]});
 }
 clearTimeout(timer);timer=setTimeout(fit,30);
}
new ResizeObserver(()=>{clearTimeout(timer);timer=setTimeout(fit,60)}).observe(document.querySelector('#map'));
window.myTrips=()=>{try{return localStorage.getItem('campus-trips-v1')}catch{return null}};
window.storeTrips=v=>{try{localStorage.setItem('campus-trips-v1',v);return true}catch{return false}};
