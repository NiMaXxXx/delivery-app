import type { Order } from '../types';
import { formatDate } from '../format';

interface Props {
  order: Order;
  onBack: () => void;
}

export default function OrderDetails({ order, onBack }: Props) {
  return (
    <section className="panel details">
      <button type="button" className="link back" onClick={onBack}>
        ← К списку заказов
      </button>
      <h1>Заказ {order.orderNumber}</h1>
      <dl>
        <div className="row">
          <dt>Номер заказа</dt>
          <dd>{order.orderNumber}</dd>
        </div>
        <div className="row">
          <dt>Город отправителя</dt>
          <dd>{order.senderCity}</dd>
        </div>
        <div className="row">
          <dt>Адрес отправителя</dt>
          <dd>{order.senderAddress}</dd>
        </div>
        <div className="row">
          <dt>Город получателя</dt>
          <dd>{order.recipientCity}</dd>
        </div>
        <div className="row">
          <dt>Адрес получателя</dt>
          <dd>{order.recipientAddress}</dd>
        </div>
        <div className="row">
          <dt>Вес груза</dt>
          <dd>{order.weight} кг</dd>
        </div>
        <div className="row">
          <dt>Дата забора груза</dt>
          <dd>{formatDate(order.pickupDate)}</dd>
        </div>
      </dl>
    </section>
  );
}
