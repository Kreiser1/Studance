import asyncio
import html
import hmac
import logging
import os
import sqlite3
import json
from datetime import datetime

from aiohttp import web
from aiogram import Bot, Dispatcher, F
from aiogram.filters import Command, CommandStart
from aiogram.fsm.context import FSMContext
from aiogram.fsm.state import State, StatesGroup
from aiogram.fsm.storage.memory import MemoryStorage
from aiogram.types import (
    BufferedInputFile,
    CallbackQuery,
    InlineKeyboardButton,
    InlineKeyboardMarkup,
    KeyboardButton,
    Message,
    ReplyKeyboardMarkup,
    ReplyKeyboardRemove
)
from dotenv import load_dotenv

load_dotenv()
BOT_TOKEN = os.getenv('BOT_TOKEN')
ADMIN_ID_RAW = os.getenv('ADMIN_ID')
STUDANCE_API_KEY = os.getenv('STUDANCE_API_KEY')
API_HOST = '127.0.0.1'
API_PORT = int(os.getenv('STUDANCE_API_PORT', '8765'))

if not BOT_TOKEN:
    raise ValueError('Не указан BOT_TOKEN в файле .env')

if not ADMIN_ID_RAW:
    raise ValueError('Не указан ADMIN_ID в файле .env')

if not STUDANCE_API_KEY or len(STUDANCE_API_KEY) < 32:
    raise ValueError('STUDANCE_API_KEY должен содержать не менее 32 символов')

try:
    ADMIN_ID = int(ADMIN_ID_RAW)
except ValueError:
    raise ValueError(
        'ADMIN_ID должен содержать только цифры. Например: ADMIN_ID=123456789'
    )

DB_FILE = 'bot_data.mysql'


def db():
    connection = sqlite3.connect(DB_FILE)
    connection.row_factory = sqlite3.Row
    return connection


def init_db():
    connection = db()

    try:
        connection.execute('''CREATE TABLE IF NOT EXISTS messages (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            user_id INTEGER NOT NULL,
            group_name TEXT NOT NULL,
            message_text TEXT NOT NULL,
            created_at TEXT NOT NULL,
            status TEXT NOT NULL DEFAULT 'new'
        )''')

        connection.execute('''CREATE TABLE IF NOT EXISTS telegram_groups (
            chat_id INTEGER PRIMARY KEY,
            group_name TEXT NOT NULL UNIQUE,
            chat_title TEXT NOT NULL,
            registered_at TEXT NOT NULL
        )''')

        connection.commit()
    finally:
        connection.close()


def save_message(user_id, group_name, text):
    connection = db()

    try:
        cursor = connection.execute(
            '''INSERT INTO messages
               (user_id, group_name, message_text, created_at)
               VALUES (?, ?, ?, ?)''',
            (
                user_id,
                group_name,
                text,
                datetime.now().strftime('%d.%m.%Y %H:%M')
            )
        )

        message_id = cursor.lastrowid
        connection.commit()
        return message_id
    finally:
        connection.close()


def get_message(message_id):
    connection = db()

    try:
        return connection.execute(
            'SELECT * FROM messages WHERE id = ?',
            (message_id,)
        ).fetchone()
    finally:
        connection.close()


def get_messages(status=None, limit=20, offset=0):
    connection = db()

    try:
        if status:
            rows = connection.execute(
                '''SELECT * FROM messages
                   WHERE status = ?
                   ORDER BY id DESC
                   LIMIT ? OFFSET ?''',
                (status, limit, offset)
            ).fetchall()
        else:
            rows = connection.execute(
                '''SELECT * FROM messages
                   ORDER BY id DESC
                   LIMIT ? OFFSET ?''',
                (limit, offset)
            ).fetchall()

        return rows
    finally:
        connection.close()


def count_messages(status=None):
    connection = db()

    try:
        if status:
            result = connection.execute(
                'SELECT COUNT(*) FROM messages WHERE status = ?',
                (status,)
            ).fetchone()
        else:
            result = connection.execute(
                'SELECT COUNT(*) FROM messages'
            ).fetchone()

        return result[0]
    finally:
        connection.close()


def set_status(message_id, status):
    connection = db()

    try:
        connection.execute(
            'UPDATE messages SET status = ? WHERE id = ?',
            (status, message_id)
        )
        connection.commit()
    finally:
        connection.close()


bot = Bot(token=BOT_TOKEN)
dp = Dispatcher(storage=MemoryStorage())


class StudentForm(StatesGroup):
    waiting_for_group = State()
    waiting_for_message = State()


class AdminReplyForm(StatesGroup):
    waiting_for_reply = State()


student_keyboard = ReplyKeyboardMarkup(
    keyboard=[
        [KeyboardButton(text='✉️ Написать ещё')]
    ],
    resize_keyboard=True
)

admin_keyboard = ReplyKeyboardMarkup(
    keyboard=[
        [
            KeyboardButton(text='📨 Новые'),
            KeyboardButton(text='📋 Все сообщения')
        ],
        [
            KeyboardButton(text='📊 Статистика'),
            KeyboardButton(text='ℹ️ Помощь')
        ]
    ],
    resize_keyboard=True
)


def is_admin(message):
    return (
        message.from_user is not None
        and message.from_user.id == ADMIN_ID
    )


@dp.message(Command('register_group'))
async def register_group(message: Message):
    if not is_admin(message):
        await message.answer(
            'Нет доступа. Зарегистрировать группу может только администратор.'
        )
        return

    if message.chat.type not in ('group', 'supergroup'):
        await message.answer(
            'Эту команду необходимо отправить непосредственно в учебной группе.'
        )
        return

    parts = (message.text or '').split(maxsplit=1)

    if len(parts) != 2 or not parts[1].strip():
        await message.answer(
            'Использование: /register_group ИСП-21'
        )
        return

    group_name = parts[1].strip()

    if len(group_name) > 50:
        await message.answer(
            'Название группы не должно превышать 50 символов.'
        )
        return

    connection = db()

    try:
        existing = connection.execute(
            'SELECT chat_id FROM telegram_groups WHERE group_name = ?',
            (group_name,)
        ).fetchone()

        if existing and existing['chat_id'] != message.chat.id:
            await message.answer(
                f'Группа {html.escape(group_name)} уже зарегистрирована в другом чате.'
            )
            return

        connection.execute(
            '''INSERT INTO telegram_groups
               (chat_id, group_name, chat_title, registered_at)
               VALUES (?, ?, ?, ?)
               ON CONFLICT(chat_id) DO UPDATE SET
                   group_name = excluded.group_name,
                   chat_title = excluded.chat_title,
                   registered_at = excluded.registered_at''',
            (
                message.chat.id,
                group_name,
                message.chat.title or 'Без названия',
                datetime.now().strftime('%d.%m.%Y %H:%M')
            )
        )

        connection.commit()

        await message.answer(
            f'✅ Группа <b>{html.escape(group_name)}</b> зарегистрирована.\n\n'
            f'Название чата: {html.escape(message.chat.title or "Без названия")}',
            parse_mode='HTML'
        )

    except sqlite3.IntegrityError:
        await message.answer(
            'Не удалось зарегистрировать группу из-за конфликта данных.'
        )
    finally:
        connection.close()


def is_api_authorized(request: web.Request) -> bool:
    supplied_key = request.headers.get('X-API-Key', '')
    return hmac.compare_digest(supplied_key, STUDANCE_API_KEY)


async def get_registered_groups(request: web.Request):
    if not is_api_authorized(request):
        return web.json_response(
            {'error': 'Нет доступа.'},
            status=401
        )

    connection = db()

    try:
        rows = connection.execute(
            '''SELECT chat_id, group_name, chat_title
               FROM telegram_groups
               ORDER BY group_name'''
        ).fetchall()

        groups = [
            {
                'chatId': row['chat_id'],
                'groupName': row['group_name'],
                'chatTitle': row['chat_title']
            }
            for row in rows
        ]

        return web.json_response({'groups': groups})

    except sqlite3.Error:
        logging.exception(
            'Ошибка получения списка Telegram-групп'
        )
        return web.json_response(
            {'error': 'Не удалось получить список групп.'},
            status=500
        )
    finally:
        connection.close()

async def send_documents(request: web.Request):
    if not is_api_authorized(request):
        return web.json_response(
            {'error': 'Нет доступа.'},
            status=401
        )

    try:
        form = await request.post()
    except Exception:
        return web.json_response(
            {'error': 'Не удалось прочитать данные запроса.'},
            status=400
        )

    try:
        chat_ids = json.loads(form.get('chatIds', ''))
    except (ValueError, TypeError):
        return web.json_response(
            {'error': 'Некорректный список групп.'},
            status=400
        )

    if (
        not isinstance(chat_ids, list)
        or not chat_ids
        or any(type(chat_id) is not int for chat_id in chat_ids)
    ):
        return web.json_response(
            {'error': 'Необходимо выбрать хотя бы одну группу.'},
            status=400
        )

    chat_ids = list(dict.fromkeys(chat_ids))
    files = form.getall('files', [])

    if not files:
        return web.json_response(
            {'error': 'Не выбраны документы.'},
            status=400
        )

    documents = []

    for uploaded_file in files:
        if not hasattr(uploaded_file, 'file'):
            return web.json_response(
                {'error': 'Некорректный файл.'},
                status=400
            )

        file_data = uploaded_file.file.read()

        if not file_data:
            return web.json_response(
                {'error': 'Один из файлов пустой.'},
                status=400
            )

        if len(file_data) > 49 * 1024 * 1024:
            return web.json_response(
                {'error': f'Файл {uploaded_file.filename} превышает допустимый размер.'},
                status=400
            )

        documents.append(
            (
                uploaded_file.filename or 'document',
                file_data
            )
        )

    connection = db()

    try:
        placeholders = ','.join('?' for _ in chat_ids)

        rows = connection.execute(
            f'''SELECT chat_id
                FROM telegram_groups
                WHERE chat_id IN ({placeholders})''',
            chat_ids
        ).fetchall()

        registered_ids = {row['chat_id'] for row in rows}

        if registered_ids != set(chat_ids):
            return web.json_response(
                {'error': 'Некоторые выбранные группы не зарегистрированы.'},
                status=400
            )
    except sqlite3.Error:
        logging.exception('Ошибка проверки групп перед рассылкой')
        return web.json_response(
            {'error': 'Не удалось проверить группы.'},
            status=500
        )
    finally:
        connection.close()

    results = []

    for chat_id in chat_ids:
        for filename, file_data in documents:
            try:
                document = BufferedInputFile(
                    file_data,
                    filename=filename
                )

                await bot.send_document(
                    chat_id=chat_id,
                    document=document
                )

                results.append({
                    'chatId': chat_id,
                    'fileName': filename,
                    'success': True
                })

            except Exception as error:
                logging.exception(
                    'Ошибка отправки документа %s в группу %s',
                    filename,
                    chat_id
                )

                results.append({
                    'chatId': chat_id,
                    'fileName': filename,
                    'success': False,
                    'error': str(error)
                })

    return web.json_response({
        'success': all(result['success'] for result in results),
        'results': results
    })

def msg_keyboard(message_id):
    return InlineKeyboardMarkup(
        inline_keyboard=[
            [
                InlineKeyboardButton(
                    text='✅ Прочитано',
                    callback_data=f'read:{message_id}'
                ),
                InlineKeyboardButton(
                    text='💬 Ответить',
                    callback_data=f'reply:{message_id}'
                )
            ],
            [
                InlineKeyboardButton(
                    text='🗄 Архив',
                    callback_data=f'archive:{message_id}'
                )
            ]
        ]
    )


def nav_keyboard(page, status):
    buttons = []

    if page > 0:
        buttons.append(
            InlineKeyboardButton(
                text='⬅️ Назад',
                callback_data=f'page:{status or "all"}:{page - 1}'
            )
        )

    if get_messages(status, 20, (page + 1) * 20):
        buttons.append(
            InlineKeyboardButton(
                text='➡️ Далее',
                callback_data=f'page:{status or "all"}:{page + 1}'
            )
        )

    return (
        InlineKeyboardMarkup(inline_keyboard=[buttons])
        if buttons
        else None
    )


async def show_admin_panel(message):
    await message.answer(
        '👩‍🏫 <b>Панель тьютора</b>\n\n'
        '📨 <b>Новые</b> — непрочитанные сообщения.\n'
        '📋 <b>Все сообщения</b> — вся история.\n'
        '📊 <b>Статистика</b> — количество сообщений.\n\n'
        'Имя, username и Telegram ID студента в панели не показываются.',
        parse_mode='HTML',
        reply_markup=admin_keyboard
    )


async def show_messages(target, status=None, page=0):
    rows = get_messages(status, 20, page * 20)

    title = {
        None: '📋 Все сообщения',
        'new': '📨 Новые сообщения',
        'read': '✅ Прочитанные',
        'archived': '🗄 Архив'
    }.get(status, '📋 Сообщения')

    if not rows:
        await target.answer(
            f'<b>{title}</b>\n\nСообщений нет.',
            parse_mode='HTML',
            reply_markup=admin_keyboard
        )
        return

    await target.answer(
        f'<b>{title}</b>\nСтраница {page + 1}:',
        parse_mode='HTML'
    )

    for row in rows:
        current_status = {
            'new': '🔴 Новое',
            'read': '🟢 Прочитано',
            'archived': '🗄 Архив'
        }.get(row['status'], row['status'])

        text = (
            f'━━━━━━━━━━━━━━━━\n'
            f'📨 <b>Сообщение №{row["id"]}</b>\n\n'
            f'🎓 <b>Группа:</b> {html.escape(row["group_name"])}\n'
            f'🕐 <b>Дата:</b> {html.escape(row["created_at"])}\n'
            f'📌 <b>Статус:</b> {current_status}\n\n'
            f'💬 <b>Сообщение:</b>\n'
            f'{html.escape(row["message_text"])}\n'
            f'━━━━━━━━━━━━━━━━'
        )

        await target.answer(
            text,
            parse_mode='HTML',
            reply_markup=msg_keyboard(row['id'])
        )

    navigation = nav_keyboard(page, status)

    if navigation:
        await target.answer('Перейти:', reply_markup=navigation)


@dp.message(CommandStart())
async def start(message: Message, state: FSMContext):
    await state.clear()

    if is_admin(message):
        await show_admin_panel(message)
        return

    await message.answer(
        '👋 Привет!\n\n'
        'Это бот <b>«Вопрос тьютору»</b>.\n\n'
        'Ты можешь анонимно задать вопрос, рассказать о проблеме '
        'или сообщить о важной ситуации.\n\n'
        'Тьютор не увидит твоё имя, username или Telegram ID '
        'в сообщении.\n\n'
        'Для начала напиши свою учебную группу 👇',
        parse_mode='HTML',
        reply_markup=ReplyKeyboardRemove()
    )

    await state.set_state(StudentForm.waiting_for_group)


@dp.message(StudentForm.waiting_for_group)
async def get_group(message: Message, state: FSMContext):
    if not message.text:
        await message.answer(
            'Пожалуйста, напиши название группы текстом.'
        )
        return

    group = message.text.strip()

    if len(group) > 50:
        await message.answer(
            'Название группы слишком длинное. Напиши ещё раз.'
        )
        return

    await state.update_data(group=group)

    await message.answer(
        f'🎓 Группа: <b>{html.escape(group)}</b>\n\n'
        'Теперь напиши сообщение для тьютора.',
        parse_mode='HTML'
    )

    await state.set_state(StudentForm.waiting_for_message)


@dp.message(StudentForm.waiting_for_message)
async def get_student_message(message: Message, state: FSMContext):
    if not message.text:
        await message.answer(
            'Пожалуйста, отправь сообщение текстом.'
        )
        return

    text = message.text.strip()

    if not text:
        await message.answer(
            'Сообщение не должно быть пустым.'
        )
        return

    data = await state.get_data()
    group = data.get('group', 'Не указана')

    message_id = save_message(
        message.from_user.id,
        group,
        text
    )

    try:
        await bot.send_message(
            ADMIN_ID,
            f'📨 <b>НОВОЕ АНОНИМНОЕ СООБЩЕНИЕ</b>\n\n'
            f'🆔 Сообщение №{message_id}\n'
            f'🎓 <b>Группа:</b> {html.escape(group)}\n\n'
            f'💬 <b>Сообщение:</b>\n{html.escape(text)}',
            parse_mode='HTML',
            reply_markup=msg_keyboard(message_id)
        )

        await message.answer(
            '✅ <b>Сообщение отправлено тьютору анонимно.</b>',
            parse_mode='HTML',
            reply_markup=student_keyboard
        )

        await state.clear()

    except Exception:
        logging.exception(
            'Ошибка при отправке сообщения тьютору'
        )

        await message.answer(
            '⚠️ Сообщение сохранено, но сейчас не удалось доставить '
            'его тьютору. Попробуй ещё раз позже.',
            reply_markup=student_keyboard
        )


@dp.message(F.text == '✉️ Написать ещё')
async def write_again(message: Message, state: FSMContext):
    if is_admin(message):
        return

    await state.clear()

    await message.answer(
        'Хорошо 👍\n\nНапиши свою учебную группу:'
    )

    await state.set_state(StudentForm.waiting_for_group)


@dp.message(F.text == '📨 Новые')
async def admin_new(message: Message):
    if is_admin(message):
        await show_messages(message, 'new', 0)


@dp.message(F.text == '📋 Все сообщения')
async def admin_all(message: Message):
    if is_admin(message):
        await show_messages(message, None, 0)


@dp.message(F.text == '📊 Статистика')
async def admin_stats(message: Message):
    if not is_admin(message):
        return

    await message.answer(
        f'📊 <b>Статистика</b>\n\n'
        f'📨 Всего: <b>{count_messages()}</b>\n'
        f'🔴 Новых: <b>{count_messages("new")}</b>\n'
        f'🟢 Прочитанных: <b>{count_messages("read")}</b>\n'
        f'🗄 В архиве: <b>{count_messages("archived")}</b>',
        parse_mode='HTML',
        reply_markup=admin_keyboard
    )


@dp.message(F.text == 'ℹ️ Помощь')
async def admin_help(message: Message):
    if not is_admin(message):
        return

    await message.answer(
        'ℹ️ <b>Помощь</b>\n\n'
        '📨 Новые — непрочитанные сообщения.\n'
        '📋 Все сообщения — история.\n'
        '📊 Статистика — количество.\n\n'
        'В сообщении:\n'
        '✅ Прочитано — отметить как прочитанное.\n'
        '💬 Ответить — отправить ответ студенту через бота.\n'
        '🗄 Архив — убрать в архив.\n\n'
        'Студенту не показывается твой Telegram-профиль.',
        parse_mode='HTML',
        reply_markup=admin_keyboard
    )


@dp.callback_query(F.data.startswith('read:'))
async def mark_read(callback: CallbackQuery):
    if callback.from_user.id != ADMIN_ID:
        await callback.answer(
            'Нет доступа.',
            show_alert=True
        )
        return

    message_id = int(callback.data.split(':')[1])

    if not get_message(message_id):
        await callback.answer(
            'Сообщение не найдено.',
            show_alert=True
        )
        return

    set_status(message_id, 'read')
    await callback.answer('Отмечено как прочитанное.')

    try:
        await callback.message.edit_reply_markup(
            reply_markup=None
        )
    except Exception:
        pass


@dp.callback_query(F.data.startswith('archive:'))
async def archive(callback: CallbackQuery):
    if callback.from_user.id != ADMIN_ID:
        await callback.answer(
            'Нет доступа.',
            show_alert=True
        )
        return

    message_id = int(callback.data.split(':')[1])

    if not get_message(message_id):
        await callback.answer(
            'Сообщение не найдено.',
            show_alert=True
        )
        return

    set_status(message_id, 'archived')
    await callback.answer('Сообщение в архиве.')

    try:
        await callback.message.edit_reply_markup(
            reply_markup=None
        )
    except Exception:
        pass


@dp.callback_query(F.data.startswith('reply:'))
async def start_reply(callback: CallbackQuery, state: FSMContext):
    if callback.from_user.id != ADMIN_ID:
        await callback.answer(
            'Нет доступа.',
            show_alert=True
        )
        return

    message_id = int(callback.data.split(':')[1])
    row = get_message(message_id)

    if not row:
        await callback.answer(
            'Сообщение не найдено.',
            show_alert=True
        )
        return

    await state.set_state(AdminReplyForm.waiting_for_reply)

    await state.update_data(
        reply_message_id=message_id
    )

    await callback.message.answer(
        f'💬 <b>Ответ на сообщение №{message_id}</b>\n\n'
        'Напиши текст ответа. Студент получит его через бота '
        'и не увидит твой Telegram-профиль.\n\n'
        'Для отмены отправь /cancel.',
        parse_mode='HTML'
    )

    await callback.answer()


@dp.message(AdminReplyForm.waiting_for_reply, Command('cancel'))
async def cancel_reply(message: Message, state: FSMContext):
    if not is_admin(message):
        return

    await state.clear()

    await message.answer(
        '❌ Ответ отменён.',
        reply_markup=admin_keyboard
    )


@dp.message(AdminReplyForm.waiting_for_reply)
async def send_reply(message: Message, state: FSMContext):
    if not is_admin(message):
        return

    if not message.text:
        await message.answer(
            'Отправь ответ текстом.'
        )
        return

    data = await state.get_data()
    message_id = data.get('reply_message_id')
    row = get_message(message_id) if message_id else None

    if not row:
        await state.clear()

        await message.answer(
            'Сообщение не найдено.',
            reply_markup=admin_keyboard
        )
        return

    try:
        await bot.send_message(
            row['user_id'],
            f'💬 <b>Ответ тьютора</b>\n\n'
            f'{html.escape(message.text.strip())}',
            parse_mode='HTML'
        )

        set_status(message_id, 'read')

        await message.answer(
            '✅ Ответ отправлен студенту.',
            reply_markup=admin_keyboard
        )

    except Exception:
        logging.exception(
            'Ошибка при отправке ответа студенту'
        )

        await message.answer(
            '❌ Не удалось отправить ответ. '
            'Возможно, студент заблокировал бота.',
            reply_markup=admin_keyboard
        )

    await state.clear()


@dp.callback_query(F.data.startswith('page:'))
async def page(callback: CallbackQuery):
    if callback.from_user.id != ADMIN_ID:
        await callback.answer(
            'Нет доступа.',
            show_alert=True
        )
        return

    _, status_value, page_value = callback.data.split(':')
    status = None if status_value == 'all' else status_value

    await callback.answer()

    await show_messages(
        callback.message,
        status,
        int(page_value)
    )


@dp.message(Command('admin'))
async def admin_command(message: Message):
    if not is_admin(message):
        await message.answer('Нет доступа.')
        return

    await show_admin_panel(message)


@dp.message(Command('cancel'))
async def cancel(message: Message, state: FSMContext):
    await state.clear()

    if is_admin(message):
        await message.answer(
            '❌ Действие отменено.',
            reply_markup=admin_keyboard
        )
    else:
        await message.answer(
            '❌ Действие отменено. Используй /start, чтобы начать заново.'
        )


async def main():
    logging.basicConfig(level=logging.INFO)
    init_db()

    app = web.Application(
        client_max_size=50 * 1024 * 1024
    )
    app.router.add_get('/groups', get_registered_groups)
    app.router.add_post('/send', send_documents)

    runner = web.AppRunner(app)
    await runner.setup()

    site = web.TCPSite(
        runner,
        API_HOST,
        API_PORT
    )

    try:
        await site.start()

        print('======================================')
        print('Бот запущен!')
        print(f'ID администратора: {ADMIN_ID}')
        print(f'База данных: {DB_FILE}')
        print(f'API: http://{API_HOST}:{API_PORT}')
        print('Остановить: Ctrl+C')
        print('======================================')

        await dp.start_polling(bot)

    finally:
        await runner.cleanup()
        await bot.session.close()


if __name__ == '__main__':
    asyncio.run(main())