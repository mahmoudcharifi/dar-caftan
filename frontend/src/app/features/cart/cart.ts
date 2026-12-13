
import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CartService, CartItem } from '../../core/services/cart';
import { DecimalPipe } from '@angular/common';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [RouterLink , DecimalPipe],
  templateUrl: './cart.html',
  styleUrl: './cart.scss',
})
export class Cart {
  private readonly cartService = inject(CartService);

  readonly items = this.cartService.items;
  readonly totalItems = this.cartService.totalItems;
  readonly totalPrice = this.cartService.totalPrice;

  increaseQuantity(item: CartItem): void {
    this.cartService.updateQuantity(
      item.slug,
      item.size,
      item.color,
      item.quantity + 1
    );
  }

  decreaseQuantity(item: CartItem): void {
    this.cartService.updateQuantity(
      item.slug,
      item.size,
      item.color,
      item.quantity - 1
    );
  }

  removeItem(item: CartItem): void {
    this.cartService.removeItem(
      item.slug,
      item.size,
      item.color
    );
  }

  clearCart(): void {
    this.cartService.clearCart();
  }
}
