function f(i="answerOptionsContainer"){const t=document.getElementById(i);if(!t)throw new Error(`Container with id ${i} not found`);function d(){const e=t.children.length;t.insertAdjacentHTML("beforeend",n(e))}function u(e){const o=e.closest(".answer-option");o&&(o.remove(),l())}function l(){const e=t.getElementsByClassName("answer-option");Array.from(e).forEach((o,s)=>{const c=o.getElementsByTagName("input");Array.from(c).forEach(r=>{const a=r.getAttribute("name");a&&r.setAttribute("name",a.replace(/\[\d+]/,`[${s}]`))})})}function n(e){return`
            <div class="answer-option border rounded p-3 mb-3">
                <div class="d-flex justify-content-end mb-2">
                    <button type="button" class="btn btn-sm btn-outline-danger" onclick="questionForm.removeAnswerOption(this)">
                        <i class="fas fa-times"></i>
                    </button>
                </div>
                <input type="hidden" name="Options[${e}].Id" value="0" />
                <div class="form-group mb-2">
                    <label class="form-label">Option Description</label>
                    <input name="Options[${e}].Description" class="form-control" required />
                </div>
                <div class="form-group">
                    <label class="form-label">Weight (0-100)</label>
                    <input name="Options[${e}].Weight" class="form-control" type="number" min="0" max="100" value="0" required />
                </div>
            </div>`}return{addAnswerOption:d,removeAnswerOption:u}}function p(i="deleteQuestionModal"){const t=document.getElementById(i);if(!t)throw new Error(`Modal with id ${i} not found`);const d=t.querySelector("#deleteQuestionForm"),u=t.querySelector("#questionIdToDelete"),l=t.querySelector("#questionToDelete"),n=window.bootstrap;if(!(n!=null&&n.Modal))throw new Error("Bootstrap.Modal not found on window");const e=new n.Modal(t);if(!d||!l)throw new Error("Required modal elements not found");document.addEventListener("click",s=>{const r=s.target.closest(".delete-question-btn");if(r instanceof HTMLElement){const a=r.dataset.questionId,m=r.dataset.questionDescription;a&&m&&o(parseInt(a,10),m)}});function o(s,c){u.value=s.toString(),l.textContent=c,e.show()}return{}}window.questionForm=f();window.deleteQuestion=p();
//# sourceMappingURL=question.entry.js.map
