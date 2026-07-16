import type { CreateOrderRequest, Order } from './types';

const BASE_URL = '/api/orders';

async function handleResponse<T>(response: Response): Promise<T> {
  if (!response.ok) {
    let message = `Ошибка запроса (${response.status})`;
    try {
      const problem = await response.json();
      if (problem?.errors) {
        message = Object.values<string[]>(problem.errors).flat().join('; ');
      } else if (problem?.title) {
        message = problem.title;
      }
    } catch {
      // тело ответа не в формате JSON — оставляем сообщение по умолчанию
    }
    throw new Error(message);
  }
  return response.json();
}

export function fetchOrders(): Promise<Order[]> {
  return fetch(BASE_URL).then((r) => handleResponse<Order[]>(r));
}

export function fetchOrder(id: number): Promise<Order> {
  return fetch(`${BASE_URL}/${id}`).then((r) => handleResponse<Order>(r));
}

export function fetchCitySuggestions(query: string): Promise<string[]> {
  return fetch(`/api/suggestions/cities?query=${encodeURIComponent(query)}`).then((r) =>
    handleResponse<string[]>(r),
  );
}

export function fetchAddressSuggestions(city: string, query: string): Promise<string[]> {
  const params = new URLSearchParams({ city, query });
  return fetch(`/api/suggestions/addresses?${params}`).then((r) => handleResponse<string[]>(r));
}

export function createOrder(request: CreateOrderRequest): Promise<Order> {
  return fetch(BASE_URL, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(request),
  }).then((r) => handleResponse<Order>(r));
}
