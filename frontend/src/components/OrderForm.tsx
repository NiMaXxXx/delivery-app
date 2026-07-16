import { useEffect, useState, type FormEvent } from 'react';
import { createOrder, fetchAddressSuggestions, fetchCitySuggestions } from '../api';
import type { Order } from '../types';

interface Props {
  onCreated: (order: Order) => void;
}

interface FormValues {
  senderCity: string;
  senderAddress: string;
  recipientCity: string;
  recipientAddress: string;
  weight: string;
  pickupDate: string;
}

// Должно совпадать с ограничением Range в CreateOrderRequest на сервере
const MAX_WEIGHT_KG = 100000;

// Форматные проверки — зеркалят AddressFormat на сервере
const CITY_PATTERN = /^[А-Яа-яЁёA-Za-z][А-Яа-яЁёA-Za-z\s.-]*$/;

function cityFormatError(value: string, label: string): string | null {
  const city = value.trim();
  if (city.length < 2 || !CITY_PATTERN.test(city)) {
    return `${label}: название города может содержать только буквы, пробелы и дефисы`;
  }
  return null;
}

function addressFormatError(value: string, label: string): string | null {
  const address = value.trim();
  if (address.length < 5 || !/[А-Яа-яЁёA-Za-z]/.test(address) || !/\d/.test(address)) {
    return `${label}: укажите улицу и номер дома, например «ул. Ленина, д. 10»`;
  }
  return null;
}

// Дата в формате ГГГГ-ММ-ДД с разумным диапазоном лет: поле type="date"
// позволяет ввести с клавиатуры год до шести цифр (например, 222222)
function isValidPickupDate(value: string): boolean {
  if (!/^\d{4}-\d{2}-\d{2}$/.test(value)) {
    return false;
  }
  const year = Number(value.slice(0, 4));
  return year >= 2000 && year <= 2100 && !Number.isNaN(new Date(value).getTime());
}

// Подсказки с сервера (DaData) с задержкой после ввода; без ключа DaData список пуст
function useSuggestions(query: string, city: string | null): string[] {
  const [items, setItems] = useState<string[]>([]);

  useEffect(() => {
    const q = query.trim();
    if (q.length < 2) {
      setItems([]);
      return;
    }
    const timer = setTimeout(() => {
      const request = city === null ? fetchCitySuggestions(q) : fetchAddressSuggestions(city, q);
      request.then(setItems).catch(() => setItems([]));
    }, 300);
    return () => clearTimeout(timer);
  }, [query, city]);

  return items;
}

const emptyForm: FormValues = {
  senderCity: '',
  senderAddress: '',
  recipientCity: '',
  recipientAddress: '',
  weight: '',
  pickupDate: '',
};

export default function OrderForm({ onCreated }: Props) {
  const [values, setValues] = useState<FormValues>(emptyForm);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [success, setSuccess] = useState<string | null>(null);

  const senderCitySuggestions = useSuggestions(values.senderCity, null);
  const recipientCitySuggestions = useSuggestions(values.recipientCity, null);
  const senderAddressSuggestions = useSuggestions(values.senderAddress, values.senderCity);
  const recipientAddressSuggestions = useSuggestions(values.recipientAddress, values.recipientCity);

  const setField = (field: keyof FormValues, value: string) => {
    setValues((prev) => ({ ...prev, [field]: value }));
  };

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setError(null);
    setSuccess(null);

    const formatError =
      cityFormatError(values.senderCity, 'Город отправителя') ??
      addressFormatError(values.senderAddress, 'Адрес отправителя') ??
      cityFormatError(values.recipientCity, 'Город получателя') ??
      addressFormatError(values.recipientAddress, 'Адрес получателя');
    if (formatError) {
      setError(formatError);
      return;
    }

    const weight = Number(values.weight.replace(',', '.'));
    if (!Number.isFinite(weight) || weight <= 0 || weight > MAX_WEIGHT_KG) {
      setError(`Вес груза должен быть числом от 0.001 до ${MAX_WEIGHT_KG.toLocaleString('ru-RU')} кг`);
      return;
    }

    if (!isValidPickupDate(values.pickupDate)) {
      setError('Укажите корректную дату забора груза (год от 2000 до 2100)');
      return;
    }

    setSubmitting(true);
    try {
      const order = await createOrder({
        senderCity: values.senderCity.trim(),
        senderAddress: values.senderAddress.trim(),
        recipientCity: values.recipientCity.trim(),
        recipientAddress: values.recipientAddress.trim(),
        weight,
        pickupDate: values.pickupDate,
      });
      onCreated(order);
      setValues(emptyForm);
      setSuccess(`Заказ ${order.orderNumber} успешно создан`);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Не удалось создать заказ');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <form onSubmit={(e) => void handleSubmit(e)} noValidate={false}>
      <div className="form-grid">
        <label>
          Город отправителя
          <input
            required
            list="sender-city-suggestions"
            value={values.senderCity}
            onChange={(e) => setField('senderCity', e.target.value)}
            placeholder="Москва"
          />
          <datalist id="sender-city-suggestions">
            {senderCitySuggestions.map((s) => (
              <option key={s} value={s} />
            ))}
          </datalist>
        </label>
        <label>
          Адрес отправителя
          <input
            required
            list="sender-address-suggestions"
            value={values.senderAddress}
            onChange={(e) => setField('senderAddress', e.target.value)}
            placeholder="ул. Тверская, д. 1"
          />
          <datalist id="sender-address-suggestions">
            {senderAddressSuggestions.map((s) => (
              <option key={s} value={s} />
            ))}
          </datalist>
        </label>
        <label>
          Город получателя
          <input
            required
            list="recipient-city-suggestions"
            value={values.recipientCity}
            onChange={(e) => setField('recipientCity', e.target.value)}
            placeholder="Санкт-Петербург"
          />
          <datalist id="recipient-city-suggestions">
            {recipientCitySuggestions.map((s) => (
              <option key={s} value={s} />
            ))}
          </datalist>
        </label>
        <label>
          Адрес получателя
          <input
            required
            list="recipient-address-suggestions"
            value={values.recipientAddress}
            onChange={(e) => setField('recipientAddress', e.target.value)}
            placeholder="Невский пр., д. 10"
          />
          <datalist id="recipient-address-suggestions">
            {recipientAddressSuggestions.map((s) => (
              <option key={s} value={s} />
            ))}
          </datalist>
        </label>
        <label>
          Вес груза, кг
          <input
            required
            type="number"
            min="0.001"
            max={MAX_WEIGHT_KG}
            step="0.001"
            value={values.weight}
            onChange={(e) => setField('weight', e.target.value)}
            placeholder="2.5"
          />
        </label>
        <label>
          Дата забора груза
          <input
            required
            type="date"
            min="2000-01-01"
            max="2100-12-31"
            value={values.pickupDate}
            onChange={(e) => setField('pickupDate', e.target.value)}
          />
        </label>
      </div>

      {error && <p className="error">{error}</p>}
      {success && <p className="success">{success}</p>}

      <button type="submit" disabled={submitting}>
        {submitting ? 'Создание…' : 'Создать заказ'}
      </button>
    </form>
  );
}
