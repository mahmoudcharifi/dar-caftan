
import { Component, signal } from '@angular/core';
import { RouterLink } from '@angular/router';

interface ShopProduct {
  id: number;
  slug: string;
  name: string;
  category: string;
  image: string;
  label: string;
}

@Component({
  selector: 'app-shop',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './shop.html',
  styleUrl: './shop.scss',
})
export class Shop {
  selectedCategory = 'all';

  readonly cartCount = signal(0);
  readonly favoriteIds = signal<number[]>([]);
  readonly addedProductId = signal<number | null>(null);

  readonly categories = [
    {
      name: 'Caftans',
      value: 'caftans',
      image: '/images/creation-caftan.jpeg',
    },
    {
      name: 'Takchitas',
      value: 'takchitas',
      image: '/images/creation-takchita.jpeg',
    },
    {
      name: 'Djellabas',
      value: 'djellabas',
      image: '/images/creation-djellaba.jpeg',
    },
  ];

  readonly products: ShopProduct[] = [
    {
      id: 1,
      slug: 'caftan-ivoire',
      name: 'Caftan Ivoire',
      category: 'caftans',
      image: '/images/product-caftan-ivoire.jpg',
      label: 'COUP DE CŒUR',
    },
    {
      id: 2,
      slug: 'takchita-emeraude',
      name: 'Takchita Émeraude',
      category: 'takchitas',
      image: '/images/product-takchita-emerald.jpg',
      label: 'NOUVEAUTÉ',
    },
    {
      id: 3,
      slug: 'caftan-champagne',
      name: 'Caftan Champagne',
      category: 'caftans',
      image: '/images/product-caftan-champagne.jpg',
      label: 'ÉLÉGANCE',
    },
    {
      id: 4,
      slug: 'djellaba-prestige',
      name: 'Djellaba Prestige',
      category: 'djellabas',
      image: '/images/product-djellaba.jpg',
      label: 'TRADITION',
    },
  ];

  get filteredProducts(): ShopProduct[] {
    if (this.selectedCategory === 'all') {
      return this.products;
    }

    return this.products.filter(
      product => product.category === this.selectedCategory
    );
  }

  selectCategory(category: string): void {
    this.selectedCategory = category;
  }

  toggleFavorite(productId: number): void {
    this.favoriteIds.update(ids =>
      ids.includes(productId)
        ? ids.filter(id => id !== productId)
        : [...ids, productId]
    );
  }

  isFavorite(productId: number): boolean {
    return this.favoriteIds().includes(productId);
  }

  addToCart(productId: number): void {
    this.cartCount.update(count => count + 1);
    this.addedProductId.set(productId);
  }
}
