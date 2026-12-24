(() => {
 const dialog=document.getElementById('employeeCreate');
 const form=dialog.querySelector('form');
 dialog.showModal();
 dialog.addEventListener('cancel',e=>{e.preventDefault();location.assign(dialog.querySelector('.hr-emp-close').href);});
 const tabs=[...dialog.querySelectorAll('[role=tab]')];
 function activate(index,focus=false){tabs.forEach((tab,i)=>{const selected=i===index;tab.setAttribute('aria-selected',selected);tab.tabIndex=selected?0:-1;document.getElementById(tab.getAttribute('aria-controls')).hidden=!selected;});if(focus)tabs[index].focus();}
 tabs.forEach((tab,i)=>{tab.onclick=()=>activate(i);tab.addEventListener('keydown',e=>{if(['ArrowLeft','ArrowRight','Home','End'].includes(e.key)){e.preventDefault();activate(e.key==='Home'?0:e.key==='End'?1:1-i,true);}});});
 form.addEventListener('submit',e=>{
   const invalid=[...form.elements].find(f=>f.willValidate&&!f.validity.valid);
   if(invalid){e.preventDefault();activate(invalid.closest('#permission-panel')?1:0);invalid.reportValidity();}
 });
 const code=form.elements['onboarding.EmployeeCode'];
 const codeLabel=document.getElementById('employeeCodeLabel');
 const showCode=()=>codeLabel.textContent=code.value.trim()||'Assigned on save';
 code.addEventListener('input',showCode);showCode();
 dialog.querySelectorAll('[data-password-toggle]').forEach(button=>button.onclick=()=>{const input=button.previousElementSibling;const show=input.type==='password';input.type=show?'text':'password';button.setAttribute('aria-pressed',show);button.textContent=show?'Hide':'Show';});
 const file=form.elements['onboarding.Photo'], img=dialog.querySelector('.hr-emp-photo img'), placeholder=img.previousElementSibling,status=dialog.querySelector('[data-photo-status]');
 let url;
 function reset(){if(url)URL.revokeObjectURL(url);url=undefined;img.removeAttribute('src');img.hidden=true;placeholder.hidden=false;status.textContent='';}
 file.onchange=()=>{reset();const f=file.files[0];if(!f)return;if(f.size>4*1024*1024||!['image/png','image/jpeg'].includes(f.type)){file.value='';status.textContent='Choose a PNG or JPEG under 4 MB.';return;}url=URL.createObjectURL(f);img.src=url;img.hidden=false;placeholder.hidden=true;status.textContent='Photo ready to save.';};
 dialog.querySelector('[data-photo-clear]').onclick=()=>{file.value='';reset();};
})();
