import type { Order } from '../types';
import { formatDate } from '../format';

interface Props {
  orders: Order[];
  onSelect: (order: Order) => void;
}

export default function OrderList({ orders, onSelect }: Props) {
  if (orders.length === 0) {
    return <p className="muted">Заказов пока нет. Создайте первый заказ.</p>;
  }

  return (
    <div className="table-wrap">
      <table>
        <thead>
          <tr>
            <th>Номер заказа</th>
            <th>Город отправителя</th>
            <th>Адрес отправителя</th>
            <th>Город получателя</th>
            <th>Адрес получателя</th>
            <th>Вес, кг</th>
            <th>Дата забора</th>
          </tr>
        </thead>
        <tbody>
          {orders.map((order) => (
            <tr
              key={order.id}
              className="clickable"
              title="Открыть заказ"
              onClick={() => onSelect(order)}
            >
              <td className="order-number">{order.orderNumber}</td>
              <td>{order.senderCity}</td>
              <td>{order.senderAddress}</td>
              <td>{order.recipientCity}</td>
              <td>{order.recipientAddress}</td>
              <td>{order.weight}</td>
              <td>{formatDate(order.pickupDate)}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
