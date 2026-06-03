const API_BASE = '/api';

function getHeaders() {
  const token = localStorage.getItem('token');
  const headers = { 'Content-Type': 'application/json' };
  if (token) headers['Authorization'] = `Bearer ${token}`;
  return headers;
}

async function request(url, options = {}) {
  const res = await fetch(`${API_BASE}${url}`, {
    headers: getHeaders(),
    ...options
  });
  if (!res.ok) {
    const error = await res.text();
    throw new Error(error || `Request failed: ${res.status}`);
  }
  if (res.status === 204) return null;
  return res.json();
}

export const api = {
  // Auth
  login: (data) => request('/Auth/login', { method: 'POST', body: JSON.stringify(data) }),
  register: (data) => request('/Auth/register', { method: 'POST', body: JSON.stringify(data) }),

  // Flats
  createFlat: (data) => request('/Flats', { method: 'POST', body: JSON.stringify(data) }),
  joinFlat: (data) => request('/Flats/join', { method: 'POST', body: JSON.stringify(data) }),
  getMyFlat: () => request('/Flats/my-flat'),
  makeAdmin: (userId) => request(`/Flats/members/${userId}/make-admin`, { method: 'PUT' }),
  removeMember: (userId) => request(`/Flats/members/${userId}`, { method: 'DELETE' }),
  updateFlat: (data) => request('/Flats', { method: 'PUT', body: JSON.stringify(data) }),

  // Expenses
  addExpense: (data) => request('/Expenses', { method: 'POST', body: JSON.stringify(data) }),
  updateExpense: (id, data) => request(`/Expenses/${id}`, { method: 'PUT', body: JSON.stringify(data) }),
  deleteExpense: (id) => request(`/Expenses/${id}`, { method: 'DELETE' }),
  getFlatExpenses: (flatId) => request(`/Expenses/flat/${flatId}`),
  getMonthlyExpenses: (flatId, year, month) => request(`/Expenses/flat/${flatId}/monthly?year=${year}&month=${month}`),
  getExpenseHistory: (id) => request(`/Expenses/${id}/history`),

  // Notes
  createNote: (data) => request('/Notes', { method: 'POST', body: JSON.stringify(data) }),
  updateNote: (id, data) => request(`/Notes/${id}`, { method: 'PUT', body: JSON.stringify(data) }),
  deleteNote: (id) => request(`/Notes/${id}`, { method: 'DELETE' }),
  getMyNotes: () => request('/Notes/my-notes'),
  getSharedNotes: (flatId) => request(`/Notes/shared/${flatId}`),

  // Borrowed Items
  addBorrowedItem: (data) => request('/BorrowedItems', { method: 'POST', body: JSON.stringify(data) }),
  markAsReturned: (id) => request(`/BorrowedItems/${id}/return`, { method: 'PUT' }),
  getLentItems: () => request('/BorrowedItems/lent'),
  getBorrowedItems: () => request('/BorrowedItems/borrowed'),

  // Budget
  setBudget: (data) => request('/Budgets', { method: 'POST', body: JSON.stringify(data) }),
  getBudgetStatus: () => request('/Budgets/status'),

  // Settlements
  settleUp: (data) => request('/Settlements', { method: 'POST', body: JSON.stringify(data) }),
  getFlatSettlements: (flatId) => request(`/Settlements/flat/${flatId}`),
  getBalances: (flatId) => request(`/Settlements/balances/${flatId}`),
  getFlatmateProfiles: (flatId) => request(`/Settlements/profiles/${flatId}`),
};
