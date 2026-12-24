(() => {
    const data = JSON.parse(document.querySelector('#catalog').textContent);
    const [department, role, position] = ['DepartmentId','JobRoleId','PositionId'].map(id => document.getElementById(id));
    const hint = document.querySelector('#assignmentHint');
    const dialog = document.querySelector('#quickAdd');
    const form = dialog.querySelector('form');
    const employee = document.getElementById('employee');
    const selected = field => field.value ? field.selectedOptions[0].text : '—';
    function updatePreview() {
        if (!employee.elements.Name) return;
        const set = (id, value) => document.getElementById('draft' + id).textContent = value;
        const name = employee.elements.Name.value.trim();
        set('Name', name || 'New employee');
        set('Avatar', name ? name.split(/\s+/).slice(0,2).map(word => word[0]).join('').toUpperCase() : '+');
        set('Email', employee.elements.Email.value.trim() || 'Work email');
        set('Department', selected(department));
        set('Role', selected(role));
        set('Position', selected(position));
        set('Status', employee.elements.Status.value);
        const date = employee.elements.HireDate.valueAsDate;
        set('Date', date ? date.toLocaleDateString('en-GB',{dateStyle:'medium',timeZone:'UTC'}) : '—');
    }
    employee.addEventListener('input', updatePreview);
    employee.addEventListener('change', updatePreview);
    function fill(select, rows, value, enabled = true) {
        select.length = 1;
        for (const row of rows) select.add(new Option(row.name, row.id));
        select.value = value || '';
        if (select.selectedIndex < 0) select.selectedIndex = 0;
        select.disabled = !enabled;
    }
    function positions(value) {
        const rows = data.positions.filter(p => p.jobRoleId === Number(role.value));
        fill(position, rows, value, !!role.value);
        document.querySelector('[data-add="Position"]').disabled = !role.value;
        updatePreview();
        hint.textContent = role.value && !rows.length ? 'No positions configured for this role. Add a position to continue.'
            : department.value && role.length === 1 ? 'No job roles configured for this department.' : '';
    }
    function roles(value, child) {
        fill(role, data.roles.filter(r => r.departmentId === Number(department.value)), value, !!department.value);
        document.querySelector('[data-add="JobRole"]').disabled = !department.value;
        positions(child);
    }
    fill(department, data.departments, data.departmentId);
    roles(data.jobRoleId, data.positionId);
    department.onchange = () => roles();
    role.onchange = () => positions();
    for (const button of document.querySelectorAll('[data-add]')) button.onclick = () => {
        form.reset();
        form.elements.kind.value = button.dataset.add;
        form.elements.parent.value = button.dataset.add === 'Position' ? role.value : department.value || 0;
        document.getElementById('quickTitle').textContent = button.textContent.slice(2);
        document.getElementById('quickParent').textContent = button.dataset.add === 'Department'
            ? 'Organization' : button.dataset.add === 'JobRole' ? selected(department) : selected(role);
        form.querySelector('[role=alert]').textContent = '';
        dialog.showModal();
        form.elements.name.focus();
    };
    form.onsubmit = async event => {
        event.preventDefault();
        const submit = form.querySelector('.primary');
        submit.disabled = true;
        try {
            const response = await fetch(form.action, {method:'POST', body:new FormData(form)});
            if (!response.headers.get('content-type')?.includes('application/json')) throw new Error('Unable to save. Check your session and try again.');
            const row = await response.json();
            if (!response.ok) throw new Error(row.error);
            if (form.elements.kind.value === 'Department') {
                data.departments.push(row);
                fill(department, data.departments, row.id);
                roles();
            } else if (form.elements.kind.value === 'JobRole') {
                data.roles.push(row);
                roles(row.id);
            } else {
                data.positions.push(row);
                positions(row.id);
            }
            dialog.close();
        } catch (error) {
            form.querySelector('[role=alert]').textContent = error.message || 'Unable to save. Try again.';
        } finally { submit.disabled = false; }
    };
})();
