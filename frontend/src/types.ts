export interface Order {
  id: number;
  orderNumber: string;
  senderCity: string;
  senderAddress: string;
  recipientCity: string;
  recipientAddress: string;
  weight: number;
  pickupDate: string;
  createdAt: string;
}

export interface CreateOrderRequest {
  senderCity: string;
  senderAddress: string;
  recipientCity: string;
  recipientAddress: string;
  weight: number;
  pickupDate: string;
}
