
import { Component, inject, signal } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { CartService } from '../../core/services/cart';

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './checkout.html',
  styleUrl: './checkout.scss',
})
export class Checkout {
  private readonly cartService = inject(CartService);

  readonly items = this.cartService.items;
  readonly totalItems = this.cartService.totalItems;

  readonly orderPrepared = signal(false);

  readonly customer = {
    firstName: '',
    lastName: '',
    phone: '',
    city: '',
    address: '',
    postalCode: '',
    notes: '',
  };

  readonly cities = [
    'Agadir',
    'Al Hoceïma',
    'Béni Mellal',
    'Casablanca',
    'Dakhla',
    'El Jadida',
    'Fès',
    'Kénitra',
    'Khémisset',
    'Khouribga',
    'Laâyoune',
    'Marrakech',
    'Meknès',
    'Mohammedia',
    'Nador',
    'Ouarzazate',
    'Oujda',
    'Rabat',
    'Safi',
    'Salé',
    'Settat',
    'Tanger',
    'Tétouan',
  ];

  submitOrder(form: NgForm): void {
    if (this.items().length === 0 || form.invalid) {
      form.control.markAllAsTouched();
      return;
    }

    this.orderPrepared.set(true);

    console.log('Demande de commande préparée :', {
      customer: this.customer,
      items: this.items(),
      paymentMethod: 'Cash on Delivery',
    });
  }
}
