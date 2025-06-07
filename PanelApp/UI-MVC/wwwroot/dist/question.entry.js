function l(e){if(!e)throw new Error("Required element not found");return e}function f(e="answerOptionsContainer"){const s=document.getElementById(e),n=l(s);function a(){const t=n.children.length;n.insertAdjacentHTML("beforeend",p(t))}function i(t){const o=t.closest(".answer-option");o&&(o.remove(),m())}function m(){const t=n.getElementsByClassName("answer-option");Array.from(t).forEach((o,u)=>{const r=o.getElementsByTagName("input");Array.from(r).forEach(c=>{const d=c.getAttribute("name")||"";c.setAttribute("name",d.replace(/\[\d+]/,`[${u}]`))})})}function p(t){return`
            <div class="answer-option border rounded p-3 mb-3">
                <div class="d-flex justify-content-end mb-2">
                    <button type="button" class="btn btn-sm btn-outline-danger" onclick="window.questionForm.removeAnswerOption(this)">
                        <i class="fas fa-times"></i>
                    </button>
                </div>
                <input type="hidden" name="Options[${t}].Id" value="0" />
                <div class="form-group mb-2">
                    <label class="form-label">Optiebeschrijving</label>
                    <input name="Options[${t}].Description" class="form-control" required />
                </div>
                <div class="form-group">
                    <label class="form-label">Gewicht (0-100)</label>
                    <input name="Options[${t}].Weight" class="form-control" type="number" min="0" max="100" value="0" required />
                </div>
            </div>`}return{addAnswerOption:a,removeAnswerOption:i}}async function b(e){if(!(await fetch(`/api/questions/${e}`,{method:"DELETE"})).ok)throw new Error(`Failed to delete question ${e}`)}function w(e="deleteQuestionModal"){const s=document.getElementById(e),n=l(s),a=l(n.querySelector("#deleteQuestionForm")),i=l(n.querySelector("#questionIdToDelete")),m=l(n.querySelector("#questionToDelete")),p=window.bootstrap,t=new p.Modal(n);document.addEventListener("click",o=>{const r=o.target.closest(".delete-question-btn");if(r instanceof HTMLElement){const c=r.dataset.questionId,d=r.dataset.questionDescription;c&&d&&g(parseInt(c,10),d,t,i,m)}}),a.addEventListener("submit",async o=>{o.preventDefault();const u=parseInt(i.value,10);try{await b(u),location.reload()}catch(r){alert("Error deleting question."),console.error(r)}})}function g(e,s,n,a,i){a.value=e.toString(),i.textContent=s,n.show()}window.questionForm=f();w();
//# sourceMappingURL=question.entry.js.map
