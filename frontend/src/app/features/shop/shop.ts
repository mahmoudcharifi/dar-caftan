
import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { DecimalPipe } from '@angular/common';

import { ProductsService } from '../../core/services/products';
import { Product } from '../../core/models/product.model';

interface ShopProduct {
  id: number;
  slug: string;
  name: string;
  category: string;
  price: number;
  image: string;
  label: string;
}

@Component({
  selector: 'app-shop',
  standalone: true,
  imports: [RouterLink, DecimalPipe],
  templateUrl: './shop.html',
  styleUrl: './shop.scss',
})
export class Shop implements OnInit {

  private readonly productsService = inject(ProductsService);

  selectedCategory = 'all';

  readonly cartCount = signal(0);
  readonly favoriteIds = signal<number[]>([]);
  readonly addedProductId = signal<number | null>(null);

  readonly isLoading = signal(true);
  readonly errorMessage = signal('');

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

  products: ShopProduct[] = [];

  ngOnInit(): void {
    this.loadProducts();
  }

  private loadProducts(): void {
    this.productsService.getAll().subscribe({
      next: (data: Product[]) => {
        this.products = data.map(product => ({
          id: product.id,
          slug: product.slug,
          name: product.name,
          category: this.normalizeCategory(product.categoryName),
          price: product.price,
          image: this.getProductImage(product),
          label: 'SÉLECTION DAR CAFTAN',
        }));

        this.isLoading.set(false);
      },

      error: (error) => {
        console.error('Erreur lors du chargement des produits :', error);

        this.errorMessage.set(
          'Impossible de charger les créations pour le moment.'
        );

        this.isLoading.set(false);
      },
    });
  }

  private normalizeCategory(categoryName: string): string {
    const normalized = categoryName.toLowerCase();

    if (normalized.includes('caftan')) return 'caftans';
    if (normalized.includes('takchita')) return 'takchitas';
    if (normalized.includes('djellaba')) return 'djellabas';

    return normalized;
  }

  private getProductImage(product: Product): string {
    const primaryImage = product.images?.find(
      image => image.isPrimary
    );

    if (primaryImage) {
      return primaryImage.imageUrl;
    }

    if (product.images?.length > 0) {
      return product.images[0].imageUrl;
    }

    const fallbackImages: Record<string, string> = {
      'caftan-ivoire': '/images/product-caftan-ivoire.jpg',
      'takchita-emeraude': '/images/product-takchita-emerald.jpg',
      'caftan-champagne': '/images/product-caftan-champagne.jpg',
      'djellaba-prestige': '/images/product-djellaba.jpg',
    };

    return fallbackImages[product.slug] ?? '/images/hero-caftan.jpeg';
  }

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
