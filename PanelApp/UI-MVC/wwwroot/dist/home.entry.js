function s(e,i){if(e.files&&e.files[0]){const l=new FileReader;l.onload=function(r){var a;const t=document.getElementById(i);t&&((a=r.target)!=null&&a.result)&&(t.src=r.target.result,t.style.display="block")},l.readAsDataURL(e.files[0])}}window.previewImage=s;
//# sourceMappingURL=home.entry.js.map
