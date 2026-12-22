const API_BASE = '/api/schedule';

let directoryData = { validGroups: [], roomSubjects: {} };
let currentSchedule = [];

// Элементы DOM
const form = document.getElementById('scheduleForm');
const formTitle = document.getElementById('formTitle');
const formModeInput = document.getElementById('formMode');
const lessonIdInput = document.getElementById('lessonId');
const daySelect = document.getElementById('dayOfWeek');
const lessonNumberSelect = document.getElementById('lessonNumber');
const groupSelect = document.getElementById('groupName');
const typeSelect = document.getElementById('lessonType');
const classroomSelect = document.getElementById('classroom');
const subjectSelect = document.getElementById('subject');
const theoreticalFields = document.getElementById('theoreticalFields');
const productionNote = document.getElementById('productionNote');
const submitBtn = document.getElementById('submitBtn');
const cancelBtn = document.getElementById('cancelBtn');
const alertBox = document.getElementById('alertBox');

const filterGroup = document.getElementById('filterGroup');
const filterDay = document.getElementById('filterDay');
const resetFiltersBtn = document.getElementById('resetFiltersBtn');
const tableBody = document.getElementById('scheduleTableBody');

// Инициализация приложения
document.addEventListener('DOMContentLoaded', async () => {
    await loadDirectory();
    resetForm();
    await loadSchedule();
});

// 1. Загрузка справочника групп и аудиторий из REST API
async function loadDirectory() {
    try {
        const response = await fetch(`${API_BASE}/directory`);
        directoryData = await response.json();

        // Заполнение списка групп в форме и в фильтре
        groupSelect.innerHTML = '';
        filterGroup.innerHTML = '<option value="">Все группы</option>';
        directoryData.validGroups.forEach(group => {
            groupSelect.add(new Option(group, group));
            filterGroup.add(new Option(group, group));
        });

        // Собираем уникальный отсортированный список ВСЕХ предметов колледжа
        const allSubjectsSet = new Set();
        Object.values(directoryData.roomSubjects).forEach(subjectsList => {
            subjectsList.forEach(subj => allSubjectsSet.add(subj));
        });

        const sortedSubjects = Array.from(allSubjectsSet).sort((a, b) => a.localeCompare(b, 'ru'));
        subjectSelect.innerHTML = '';
        sortedSubjects.forEach(subj => {
            subjectSelect.add(new Option(subj, subj));
        });

        updateRoomsForSelectedSubject();
    } catch (err) {
        showAlert('Ошибка загрузки справочника колледжа.', 'error');
    }
}

// Обновление списка аудиторий при смене учебного предмета
function updateRoomsForSelectedSubject(selectedRoom = null) {
    const chosenSubject = subjectSelect.value;
    classroomSelect.innerHTML = '';

    // Находим все аудитории, в которых разрешен выбранный предмет
    const allowedRooms = Object.keys(directoryData.roomSubjects)
        .filter(room => directoryData.roomSubjects[room].includes(chosenSubject))
        .sort((a, b) => Number(a) - Number(b));

    allowedRooms.forEach(room => {
        classroomSelect.add(new Option(`Ауд. ${room}`, room));
    });

    if (selectedRoom && allowedRooms.includes(String(selectedRoom))) {
        classroomSelect.value = String(selectedRoom);
    }
}

subjectSelect.addEventListener('change', () => updateRoomsForSelectedSubject());

// Переключение между Теоретическим и Производственным обучением
typeSelect.addEventListener('change', toggleLessonTypeUI);

function toggleLessonTypeUI() {
    const isProduction = typeSelect.value === 'Production';
    theoreticalFields.classList.toggle('hidden', isProduction);
    productionNote.classList.toggle('hidden', !isProduction);
}

// 2. Получение расписания через GET /api/schedule
async function loadSchedule() {
    const params = new URLSearchParams();
    if (filterGroup.value) params.append('group', filterGroup.value);
    if (filterDay.value) params.append('day', filterDay.value);

    const url = params.toString() ? `${API_BASE}?${params}` : API_BASE;

    try {
        const response = await fetch(url);
        currentSchedule = await response.json();
        renderTable(currentSchedule);
    } catch (err) {
        tableBody.innerHTML = '<tr><td colspan="7" class="empty-cell">Не удалось загрузить данные с сервера.</td></tr>';
    }
}

function renderTable(items) {
    if (!items || items.length === 0) {
        tableBody.innerHTML = '<tr><td colspan="7" class="empty-cell">Занятий по выбранным критериям нет.</td></tr>';
        return;
    }

    tableBody.innerHTML = items.map(item => {
        const isProd = item.type === 'Production';
        const badge = isProd
            ? '<span class="badge badge-prod">Практика (ПО)</span>'
            : '<span class="badge badge-theory">Теория</span>';
        const location = isProd ? 'Мастерские' : `ауд. ${item.classroom}`;

        return `
            <tr>
                <td><strong>${item.dayOfWeek}</strong></td>
                <td>${item.lessonNumber}</td>
                <td>${item.groupName}</td>
                <td>${badge}</td>
                <td>${item.subject}</td>
                <td>${location}</td>
                <td class="actions-cell">
                    <button class="btn btn-sm btn-edit" onclick="startEdit('${item.id}')">Изменить</button>
                    <button class="btn btn-sm btn-replace" onclick="startReplace('${item.id}')">Замена</button>
                    <button class="btn btn-sm btn-delete" onclick="deleteLesson('${item.id}')">Удалить</button>
                </td>
            </tr>
        `;
    }).join('');
}

// Фильтры
filterGroup.addEventListener('change', loadSchedule);
filterDay.addEventListener('change', loadSchedule);
resetFiltersBtn.addEventListener('click', () => {
    filterGroup.value = '';
    filterDay.value = '';
    loadSchedule();
});

// 3. Отправка формы: Создание (POST), Редактирование (PUT) или Замена (PUT /replace)
form.addEventListener('submit', async (e) => {
    e.preventDefault();
    hideAlert();

    const mode = formModeInput.value;
    const id = lessonIdInput.value;
    const isProduction = typeSelect.value === 'Production';

    const lessonData = {
        dayOfWeek: daySelect.value,
        lessonNumber: Number(lessonNumberSelect.value),
        groupName: groupSelect.value,
        type: typeSelect.value,
        subject: isProduction ? 'ПО' : subjectSelect.value,
        classroom: isProduction ? null : Number(classroomSelect.value)
    };

    let url = API_BASE;
    let method = 'POST';
    let bodyPayload = lessonData;

    if (mode === 'edit') {
        url = `${API_BASE}/${id}`;
        method = 'PUT';
    } else if (mode === 'replace') {
        url = `${API_BASE}/${id}/replace`;
        method = 'PUT';
        bodyPayload = {
            type: lessonData.type,
            subject: lessonData.subject,
            classroom: lessonData.classroom
        };
    }

    try {
        const response = await fetch(url, {
            method,
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(bodyPayload)
        });

        if (!response.ok) {
            const errData = await response.json();
            showAlert(errData.error || 'Ошибка при сохранении занятия.', 'error');
            return;
        }

        const messages = {
            create: 'Занятие успешно добавлено в расписание.',
            edit: 'Пункт расписания успешно обновлен.',
            replace: 'Замена в расписании успешно выполнена.'
        };
        showAlert(messages[mode], 'success');
        resetForm();
        await loadSchedule();
    } catch (err) {
        showAlert('Ошибка соединения с сервером.', 'error');
    }
});

// Подготовка формы для полного редактирования
window.startEdit = function(id) {
    const item = currentSchedule.find(x => x.id === id);
    if (!item) return;

    fillForm(item);
    formModeInput.value = 'edit';
    formTitle.textContent = 'Редактировать занятие';
    submitBtn.textContent = 'Сохранить изменения';
    setContextFieldsDisabled(false);
    cancelBtn.classList.remove('hidden');
};

// Подготовка формы для оперативной замены
window.startReplace = function(id) {
    const item = currentSchedule.find(x => x.id === id);
    if (!item) return;

    fillForm(item);
    formModeInput.value = 'replace';
    formTitle.textContent = `Замена (${item.dayOfWeek}, ${item.lessonNumber} ур., гр. ${item.groupName})`;
    submitBtn.textContent = 'Выполнить замену';
    setContextFieldsDisabled(true); // День, урок и группа фиксируются при замене
    cancelBtn.classList.remove('hidden');
};

function fillForm(item) {
    hideAlert();
    lessonIdInput.value = item.id;
    daySelect.value = item.dayOfWeek;
    lessonNumberSelect.value = item.lessonNumber;
    groupSelect.value = item.groupName;
    typeSelect.value = item.type;
    toggleLessonTypeUI();

    if (item.type === 'Theoretical' && item.classroom) {
        subjectSelect.value = item.subject;
        updateRoomsForSelectedSubject(item.classroom);
    }
}

function setContextFieldsDisabled(disabled) {
    daySelect.disabled = disabled;
    lessonNumberSelect.disabled = disabled;
    groupSelect.disabled = disabled;
}

cancelBtn.addEventListener('click', resetForm);

function resetForm() {
    formModeInput.value = 'create';
    lessonIdInput.value = '';
    formTitle.textContent = 'Добавить занятие';
    submitBtn.textContent = 'Сохранить в расписание';
    setContextFieldsDisabled(false);
    typeSelect.value = 'Theoretical';
    toggleLessonTypeUI();
    updateRoomsForSelectedSubject();
    cancelBtn.classList.add('hidden');
}

// 4. Удаление записи через DELETE /api/schedule/{id}
window.deleteLesson = async function(id) {
    if (!confirm('Удалить это занятие из расписания?')) return;

    try {
        const response = await fetch(`${API_BASE}/${id}`, { method: 'DELETE' });
        if (response.ok) {
            showAlert('Занятие удалено из расписания.', 'success');
            if (lessonIdInput.value === id) resetForm();
            await loadSchedule();
        } else {
            showAlert('Не удалось удалить занятие.', 'error');
        }
    } catch (err) {
        showAlert('Ошибка соединения с сервером.', 'error');
    }
};

function showAlert(text, type) {
    alertBox.textContent = text;
    alertBox.className = `alert ${type}`;
}

function hideAlert() {
    alertBox.className = 'alert hidden';
}