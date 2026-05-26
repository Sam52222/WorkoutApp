// Адрес вашего API (порт 5245, как вы запустили)
const API_BASE = 'http://localhost:5245/api/workouts';

// Загрузка всех тренировок и отображение в таблице
async function loadWorkouts() {
    const tbody = document.getElementById('workoutsList');
    try {
        const response = await fetch(API_BASE);
        if (!response.ok) throw new Error('Ошибка загрузки');
        const workouts = await response.json();

        if (workouts.length === 0) {
            tbody.innerHTML = '<tr class="empty-row"><td colspan="6">📭 Пока нет тренировок. Добавьте первую!</td></tr>';
            return;
        }

        tbody.innerHTML = '';
        for (const w of workouts) {
            const row = tbody.insertRow();

            // Название + описание
            row.insertCell(0).innerHTML = `<strong>${escapeHtml(w.name)}</strong><br><small style="color:#5b6e8c;">${escapeHtml(w.description || '')}</small>`;

            // Пользователь
            row.insertCell(1).innerText = w.userName;

            // Дата и время
            const dateObj = new Date(w.scheduledDate);
            const formatted = dateObj.toLocaleString('ru-RU', { day: '2-digit', month: '2-digit', hour: '2-digit', minute: '2-digit' });
            row.insertCell(2).innerText = formatted;

            // Статус (выпадающий список)
            const statusCell = row.insertCell(3);
            const select = document.createElement('select');
            select.className = 'status-select';
            const statuses = ['Planned', 'InProgress', 'Completed', 'Cancelled'];
            statuses.forEach(s => {
                const opt = document.createElement('option');
                opt.value = s;
                let text = '';
                if (s === 'Planned') text = '📅 Запланирована';
                else if (s === 'InProgress') text = '🏃 В процессе';
                else if (s === 'Completed') text = '✅ Выполнена';
                else text = '❌ Отменена';
                opt.textContent = text;
                if (w.status === s) opt.selected = true;
                select.appendChild(opt);
            });
            select.addEventListener('change', async () => {
                await updateStatus(w.id, select.value);
                await loadWorkouts(); // перезагрузить таблицу
            });
            statusCell.appendChild(select);

            // Интенсивность с иконкой
            let intensityIcon = '';
            if (w.intensity === 'Low') intensityIcon = '🟢 Низкая';
            else if (w.intensity === 'Medium') intensityIcon = '🟡 Средняя';
            else intensityIcon = '🔴 Высокая';
            row.insertCell(4).innerText = intensityIcon;

            // Кнопка удаления
            const actionCell = row.insertCell(5);
            const delBtn = document.createElement('button');
            delBtn.innerText = '🗑️';
            delBtn.className = 'delete-btn';
            delBtn.title = 'Удалить тренировку';
            delBtn.onclick = async () => {
                if (confirm(`Удалить тренировку "${w.name}"?`)) {
                    await deleteWorkout(w.id);
                    await loadWorkouts();
                }
            };
            actionCell.appendChild(delBtn);
        }
    } catch (err) {
        console.error(err);
        tbody.innerHTML = '<tr class="empty-row"><td colspan="6">⚠️ Не удалось загрузить тренировки. Убедитесь, что API запущен на порту 5245.</td></tr>';
    }
}

// Добавление новой тренировки
async function createWorkout() {
    const name = document.getElementById('name').value.trim();
    const userName = document.getElementById('userName').value.trim();
    const scheduledDate = document.getElementById('scheduledDate').value;
    const intensity = document.getElementById('intensity').value;
    const description = document.getElementById('description').value.trim();

    if (!name || !userName || !scheduledDate) {
        alert('Пожалуйста, заполните название, пользователя и дату тренировки.');
        return;
    }

    const newWorkout = {
        name: name,
        userName: userName,
        scheduledDate: scheduledDate,
        intensity: intensity,
        description: description
    };

    try {
        const response = await fetch(API_BASE, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(newWorkout)
        });
        if (!response.ok) {
            const errorData = await response.json();
            throw new Error(errorData.error || 'Ошибка добавления');
        }
        // Очистка формы
        document.getElementById('name').value = '';
        document.getElementById('userName').value = '';
        document.getElementById('scheduledDate').value = '';
        document.getElementById('description').value = '';
        document.getElementById('intensity').value = 'Medium';
        await loadWorkouts();
    } catch (err) {
        alert(`Не удалось добавить: ${err.message}`);
    }
}

// Изменение статуса
async function updateStatus(id, newStatus) {
    try {
        await fetch(`${API_BASE}/${id}/status`, {
            method: 'PUT',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(newStatus)
        });
    } catch (err) {
        console.error('Ошибка изменения статуса', err);
    }
}

// Удаление тренировки
async function deleteWorkout(id) {
    try {
        await fetch(`${API_BASE}/${id}`, { method: 'DELETE' });
    } catch (err) {
        console.error('Ошибка удаления', err);
    }
}

// Защита от XSS (преобразование спецсимволов)
function escapeHtml(str) {
    if (!str) return '';
    return str.replace(/[&<>]/g, function(m) {
        if (m === '&') return '&amp;';
        if (m === '<') return '&lt;';
        if (m === '>') return '&gt;';
        return m;
    });
}

// Назначение обработчика на кнопку добавления
document.getElementById('createBtn').addEventListener('click', createWorkout);

// Загружаем тренировки при открытии страницы
loadWorkouts();
// === ПРОСТАЯ АВТОРИЗАЦИЯ ===

// 1. Загружаем сохранённое имя из localStorage (если есть)
let currentUser = localStorage.getItem('workoutUserName') || '';

// 2. Функция обновления интерфейса после входа/выхода
function updateUserDisplay() {
    const displaySpan = document.getElementById('currentUserDisplay');
    const userNameInput = document.getElementById('userName');
    
    if (currentUser) {
        // Если пользователь вошёл
        displaySpan.innerText = `✅ Вы вошли как: ${currentUser}`;
        // Автоматически подставляем имя в поле "Пользователь" формы
        userNameInput.value = currentUser;
        // Делаем поле "Пользователь" недоступным для редактирования
        userNameInput.disabled = true;
    } else {
        // Если не вошёл
        displaySpan.innerText = '❌ Не авторизованы. Введите имя.';
        // Очищаем поле и разрешаем редактирование
        userNameInput.value = '';
        userNameInput.disabled = false;
    }
}

// 3. Обработчик нажатия на кнопку "Войти"
document.getElementById('loginBtn').addEventListener('click', () => {
    const nameInput = document.getElementById('authName');
    const name = nameInput.value.trim();
    
    if (name !== '') {
        // Сохраняем имя в localStorage
        localStorage.setItem('workoutUserName', name);
        currentUser = name;
        updateUserDisplay();    // обновляем интерфейс
        nameInput.value = '';   // очищаем поле ввода имени
    } else {
        alert('Пожалуйста, введите имя');
    }
});

// 4. При загрузке страницы вызываем обновление интерфейса
updateUserDisplay();