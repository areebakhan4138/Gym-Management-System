const $ = id => document.getElementById(id);

const key = 'phoenixGymMembers';

let data;

try {
    data = JSON.parse(localStorage.getItem(key)) || {
        next: 1,
        members: []
    };
} catch {
    data = {
        next: 1,
        members: []
    };
}

let editing = null;
let timer;

// Save Data
function save() {
    localStorage.setItem(key, JSON.stringify(data));
}

// Notification
function notify(msg) {
    $('toast').textContent = msg;
    $('toast').classList.remove('hidden');

    clearTimeout(timer);

    timer = setTimeout(() => {
        $('toast').classList.add('hidden');
    }, 2500);
}

// Member Growth Graph
function renderGrowth() {
    const chart = $('growthChart');

    if (!chart) return;

    const now = new Date();

    const months = Array.from({ length: 6 }, (_, i) => {
        const date = new Date(
            now.getFullYear(),
            now.getMonth() - 5 + i,
            1
        );

        const count = data.members.filter(m => {
            const d = new Date(m.created);

            return (
                d.getFullYear() === date.getFullYear() &&
                d.getMonth() === date.getMonth()
            );
        }).length;

        return {
            label: date.toLocaleString('en', {
                month: 'short'
            }),
            count: count
        };
    });

    const max = Math.max(
        1,
        ...months.map(m => m.count)
    );

    chart.innerHTML = months.map(m => `
        <div class="chart-column">
            <strong>${m.count}</strong>

            <div class="chart-track">
                <div
                    class="chart-bar"
                    style="height:${m.count / max * 100}%"
                ></div>
            </div>

            <small>${m.label}</small>
        </div>
    `).join('');
}

// Display Members
function render() {
    const q = $('searchInput').value.toLowerCase();

    const list = data.members.filter(m =>
        m.name.toLowerCase().includes(q) ||
        m.id.toLowerCase().includes(q)
    );

    $('totalMembers').textContent = data.members.length;
    $('totalRecords').textContent = data.members.length;

    const now = new Date();

    $('newMembers').textContent = data.members.filter(m => {
        const d = new Date(m.created);

        return (
            d.getMonth() === now.getMonth() &&
            d.getFullYear() === now.getFullYear()
        );
    }).length;

    const body = $('memberTable');

    body.replaceChildren();

    for (const m of list) {
        const tr = document.createElement('tr');

        for (const v of [
            m.id,
            m.name,
            m.age,
            m.phone,
            m.email
        ]) {
            const td = document.createElement('td');

            td.textContent = v;
            tr.append(td);
        }

        const td = document.createElement('td');

        const actions = [
            ['Edit', () => openForm(m)],
            ['Delete', () => remove(m.id)]
        ];

        for (const [label, fn] of actions) {
            const b = document.createElement('button');

            b.className = 'action';
            b.textContent = label;
            b.onclick = fn;

            td.append(b);
        }

        tr.append(td);
        body.append(tr);
    }

    $('emptyMessage').classList.toggle(
        'hidden',
        list.length > 0
    );

    renderGrowth();
}

// Open Member Form
function openForm(m = null) {
    editing = m ? m.id : null;

    $('memberForm').reset();

    $('modalTitle').textContent = m
        ? 'Update Member'
        : 'Add Member';

    if (m) {
        $('memberName').value = m.name;
        $('memberAge').value = m.age;
        $('memberPhone').value = m.phone;
        $('memberEmail').value = m.email;
    }

    $('memberModal').classList.remove('hidden');
    $('memberName').focus();
}

// Close Member Form
function closeForm() {
    $('memberModal').classList.add('hidden');
    editing = null;
}

// Delete Member
function remove(id) {
    if (!confirm('Delete this member?')) {
        return;
    }

    data.members = data.members.filter(
        m => m.id !== id
    );

    save();
    render();
    notify('Member deleted');
}

// Add and Update Member
$('memberForm').onsubmit = e => {
    e.preventDefault();

    const name = $('memberName').value.trim();
    const phone = $('memberPhone').value.trim();

    if (!name || !phone) {
        return;
    }

    const fields = {
        name: name,
        age: Number($('memberAge').value),
        phone: phone,
        email: $('memberEmail').value.trim()
    };

    if (editing) {
        Object.assign(
            data.members.find(m => m.id === editing),
            fields
        );

        notify('Member updated');
    } else {
        data.members.push({
            id: 'M' + String(data.next++).padStart(3, '0'),
            ...fields,
            created: new Date().toISOString()
        });

        notify('Member added');
    }

    save();
    closeForm();
    render();
};

// Buttons
$('addBtn').onclick = () => openForm();

$('openFormBtn').onclick = () => openForm();

$('closeModalBtn').onclick = closeForm;

$('memberModal').onclick = e => {
    if (e.target === $('memberModal')) {
        closeForm();
    }
};

// Escape Key
document.addEventListener('keydown', e => {
    if (e.key === 'Escape') {
        closeForm();
    }
});

// Search
$('searchInput').oninput = render;

// Navigation
function nav(id) {
    document.querySelectorAll('.nav').forEach(b => {
        b.classList.toggle('active', b.id === id);
    });
}

$('dashboardBtn').onclick = () => {
    nav('dashboardBtn');

    window.scrollTo({
        top: 0,
        behavior: 'smooth'
    });
};

$('membersBtn').onclick = () => {
    nav('membersBtn');

    $('memberPanel').scrollIntoView({
        behavior: 'smooth'
    });
};

// Dark and Light Mode
$('themeBtn').onclick = () => {
    document.body.classList.toggle('light');

    $('themeBtn').textContent =
        document.body.classList.contains('light')
        ? '☀'
        : '☾';
};

// Initial Load
render();

// All Dashboard Sections

const dashboardSections = document.querySelectorAll(
    '.hero, .stats, .growth-panel'
);

const sections = {
    membersBtn: 'memberPanel',
    trainersBtn: 'trainerPanel',
    staffBtn: 'staffPanel',
    assignmentBtn: 'assignmentPanel',
    attendanceBtn: 'attendancePanel',
    reportsBtn: 'reportsPanel',
    membershipBtn: 'membershipPanel',
    packagesBtn: 'packagesPanel',
    paymentsBtn: 'paymentsPanel'
};

function showSection(buttonId) {

    // Hide dashboard content
    dashboardSections.forEach(section => {
        section.classList.add('hidden');
    });

    // Hide all panels
    document.querySelectorAll('main .panel')
        .forEach(panel => {
            panel.classList.add('hidden');
        });

    // Show selected panel
    const panelId = sections[buttonId];

    if (panelId) {
        $(panelId).classList.remove('hidden');
    }

    nav(buttonId);

    window.scrollTo({
        top: 0,
        behavior: 'smooth'
    });
}

// Sidebar Navigation

Object.keys(sections).forEach(buttonId => {

    $(buttonId).onclick = () => {
        showSection(buttonId);
    };

});

// Dashboard

$('dashboardBtn').onclick = () => {

    document.querySelectorAll('main .panel')
        .forEach(panel => {
            panel.classList.add('hidden');
        });

    dashboardSections.forEach(section => {
        section.classList.remove('hidden');
    });

    $('memberPanel').classList.remove('hidden');

    nav('dashboardBtn');

    window.scrollTo({
        top: 0,
        behavior: 'smooth'
    });
};

// Add Member

$('addBtn').onclick = () => {
    showSection('membersBtn');
    openForm();
};

