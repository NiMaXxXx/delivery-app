import { useCallback, useEffect, useState } from 'react';
import { fetchOrders } from './api';
import type { Order } from './types';
import OrderForm from './components/OrderForm';
import OrderList from './components/OrderList';
import OrderDetails from './components/OrderDetails';

export default function App() {
  const [orders, setOrders] = useState<Order[]>([]);
  const [selectedOrder, setSelectedOrder] = useState<Order | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const loadOrders = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      setOrders(await fetchOrders());
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Не удалось загрузить заказы');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    void loadOrders();
  }, [loadOrders]);

  const handleOrderCreated = (order: Order) => {
    setOrders((prev) => [order, ...prev]);
  };

  if (selectedOrder) {
    return (
      <div className="container">
        <OrderDetails order={selectedOrder} onBack={() => setSelectedOrder(null)} />
      </div>
    );
  }

  return (
    <div className="container">
      <h1>Приемка заказов на доставку</h1>
      <div className="layout">
        <section className="panel">
          <h2>Новый заказ</h2>
          <OrderForm onCreated={handleOrderCreated} />
        </section>
        <section className="panel">
          <h2>Список заказов</h2>
          {loading && <p className="muted">Загрузка…</p>}
          {error && (
            <p className="error">
              {error}{' '}
              <button type="button" className="link" onClick={() => void loadOrders()}>
                Повторить
              </button>
            </p>
          )}
          {!loading && !error && <OrderList orders={orders} onSelect={setSelectedOrder} />}
        </section>
      </div>
    </div>
  );
}
