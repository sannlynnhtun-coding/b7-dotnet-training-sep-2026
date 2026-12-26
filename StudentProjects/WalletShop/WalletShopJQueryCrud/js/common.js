// ===== Shared constants =====

// localStorage table names (each page stores its list under one key)
const TableNames = {
    wallets: 'ws_wallets',
    users:   'ws_users',
    sales:   'ws_sales'
};

// prefixes used when generating codes: WLT-0001, USR-0001, INV-00001
const CodePrefixes = {
    wallet: 'WAL-',
    user:   'USR-',
    sale:   'INV-'
};

// wallet gender values saved as 1/2/3, shown as labels
const Genders = {
    1: 'Men',
    2: 'Women',
    3: 'Unisex'
};

// build a code like prefix + padded number, e.g. makeCode('WLT-', 3) -> WLT-0003
function makeCode(prefix, no, pad = 4) {
    return prefix + String(no).padStart(pad, '0');
}

// ===== Shared storage helpers =====

// read a list from localStorage (empty array when nothing saved yet)
function getFromStorage(tableName) {
    let list     = [];
    let existing = localStorage.getItem(tableName);
    if (existing != null) {
        list = JSON.parse(existing);
    }
    return list;
}

// overwrite a list in localStorage
function saveToStorage(tableName, list) {
    localStorage.setItem(tableName, JSON.stringify(list));
}

// confirm with the user, then remove one row by index; returns true when deleted
function deleteFromStorage(tableName, index) {
    const isDelete = confirm('Are you sure want to delete?');
    if (!isDelete) return false;

    let list = getFromStorage(tableName);
    list.splice(index, 1);
    saveToStorage(tableName, list);

    return true;
}

// ===== Shared dropdown helpers =====

// fill a <select> with saved users; option value is userCode
function appendUserOptions(selector) {
    const users = getFromStorage(TableNames.users);
    for (let i = 0; i < users.length; i++) {
        const u = users[i];
        $(selector).append(`<option value="${u.userCode}">${u.fullName} (${u.userCode})</option>`);
    }
    return users;
}

// fill a <select> with gender options taken from the Genders map
function appendGenderOptions(selector) {
    for (const key in Genders) {
        $(selector).append(`<option value="${key}">${Genders[key]}</option>`);
    }
}
