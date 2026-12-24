(() => {
    const dialog = document.querySelector('#catalogEditor');
    const form = dialog.querySelector('form');
    const fields = form.elements;
    const error = form.querySelector('[role=alert]');
    const submit = form.querySelector('[type=submit]');
    const department = document.querySelector('[data-department]');
    const names = { Department:'department', JobRole:'job role', Position:'position' };
    for (const button of document.querySelectorAll('[data-kind]')) {
        button.onclick = () => {
            const data = button.dataset;
            const archive = button.hasAttribute('data-archive');
            form.reset();
            error.textContent = '';
            fields.kind.value = data.kind;
            fields.id.value = data.id || 0;
            fields.parent.value = data.parent || 0;
            fields.archive.value = archive;
            fields.name.value = data.name || '';
            fields.name.readOnly = archive;
            fields.manager.value = data.manager || '';
            fields.description.value = data.description || '';
            const extra = form.querySelector('fieldset');
            extra.hidden = extra.disabled = archive || data.kind !== 'Department';
            dialog.querySelector('#archiveNote').hidden = !archive;
            dialog.querySelector('#editorContext').textContent = data.kind === 'Department' ? 'Organization'
                : button.closest('details')?.querySelector('summary')?.textContent || department.querySelector('h2').textContent;
            const action = archive ? 'Archive' : data.id ? 'Edit' : 'Add';
            dialog.querySelector('h2').textContent = action + ' ' + names[data.kind];
            submit.textContent = archive ? 'Archive' : data.id ? 'Save changes' : 'Add ' + names[data.kind];
            dialog.showModal();
            if (!archive) fields.name.select();
        };
    }
    form.onsubmit = async event => {
        event.preventDefault();
        submit.disabled = true;
        const payload = new FormData(form);
        try {
            const response = await fetch(form.action, { method:'POST', body:payload });
            if (!response.headers.get('content-type')?.includes('application/json')) throw new Error('Refresh the page and try again.');
            const row = await response.json();
            if (!response.ok) throw new Error(row.error || 'Unable to save changes.');
            const url = new URL(location.href);
            const kind = payload.get('kind');
            if (kind === 'Department') url.searchParams.delete('q');
            url.searchParams.set('selected', kind === 'Department' ? row.id : department.dataset.department);
            url.searchParams.set('role', kind === 'Position' ? row.jobRoleId : kind === 'JobRole' ? row.id : 0);
            location.assign(url);
        } catch (err) {
            error.textContent = err.message;
            submit.disabled = false;
        }
    };
})();
