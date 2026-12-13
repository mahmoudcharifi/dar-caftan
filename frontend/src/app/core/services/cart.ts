
import { computed, Injectable, signal, inject, PLATFORM_ID } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';

export interface CartItem {
  id: number;
  slug: string;
  name: string;
  image: string;
  size: string;
  color: string;
  price: number;
  stockQuantity: number;
  quantity: number;
}

@Injectable({
  providedIn: 'root',
})
export class CartService {
  private readonly platformId = inject(PLATFORM_ID);
  private readonly storageKey = 'dar-caftan-cart';

  readonly items = signal<CartItem[]>([]);

  readonly totalItems = computed(() =>
    this.items().reduce((total, item) => total + item.quantity, 0)

  );

  readonly totalPrice = computed(() =>
    this.items().reduce(
      (total, item) => total + item.price * item.quantity,
      0
    )
  );

  constructor() {
    if (isPlatformBrowser(this.platformId)) {
      this.loadCart();
    }
  }

  addItem(
    item: Omit<CartItem, 'quantity'>,
    quantity: number = 1
  ): void {
    if (
      !Number.isFinite(item.price) ||
      item.price < 0 ||
      item.stockQuantity <= 0 ||
      quantity <= 0
    ) {
      return;
    }

    const existingItem = this.items().find(
      current =>
        current.slug === item.slug &&
        current.size === item.size &&
        current.color === item.color
    );

    if (existingItem) {
      this.items.update(items =>
        items.map(current =>
          current === existingItem
            ? {
                ...current,
                price: item.price,
                stockQuantity: item.stockQuantity,
                quantity: Math.min(
                  current.quantity + quantity,
                  item.stockQuantity
                ),
              }
            : current
        )
      );
    } else {
      this.items.update(items => [
        ...items,
        {
          ...item,
          quantity: Math.min(quantity, item.stockQuantity),
        },
      ]);
    }

    this.saveCart();
  }

  removeItem(slug: string, size: string, color: string): void {
    this.items.update(items =>
      items.filter(
        item =>
          !(
            item.slug === slug &&
            item.size === size &&
            item.color === color
          )
      )
    );

    this.saveCart();
  }

  updateQuantity(
    slug: string,
    size: string,
    color: string,
    quantity: number
  ): void {
    if (quantity <= 0) {
      this.removeItem(slug, size, color);
      return;
    }

    this.items.update(items =>
      items.map(item =>
        item.slug === slug &&
        item.size === size &&
        item.color === color
          ? {
              ...item,
              quantity: Math.min(quantity, item.stockQuantity),
            }
          : item
      )
    );

    this.saveCart();
  }

  clearCart(): void {
    this.items.set([]);
    this.saveCart();
  }

  private loadCart(): void {
    try {
      const savedCart = localStorage.getItem(this.storageKey);

      if (savedCart) {
        const parsedCart: CartItem[] = JSON.parse(savedCart);

        if (Array.isArray(parsedCart)) {
          // Les anciens paniers ne contiennent pas encore le prix ni le stock.
          // On les vide pour éviter d'utiliser des données incomplètes.
          const isValidCart = parsedCart.every(
            item =>
              typeof item.price === 'number' &&
              typeof item.stockQuantity === 'number'
          );

          this.items.set(isValidCart ? parsedCart : []);
        }
      }
    } catch (error) {
      console.error('Erreur lors du chargement du panier :', error);
      this.items.set([]);
    }
  }

  private saveCart(): void {
    if (isPlatformBrowser(this.platformId)) {
      localStorage.setItem(
        this.storageKey,
        JSON.stringify(this.items())
      );
    }
  }
}
