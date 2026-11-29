
import { Component, OnInit, inject, signal } from '@angular/core';


import { ProductsService } from '../../../../core/services/products';
import { Product } from '../../../../core/models/product.model';
import { DecimalPipe } from '@angular/common';
import { RouterLink } from '@angular/router';


interface FeaturedProduct extends Product {
  displayImage: string;
  label: string;
}

@Component({
  selector: 'app-featured-products',
  standalone: true,
  imports: [RouterLink , DecimalPipe],
  templateUrl: './featured-products.html',
  styleUrl: './featured-products.scss',
})
export class FeaturedProducts implements OnInit {

  private readonly productsService = inject(ProductsService);

  readonly products = signal<FeaturedProduct[]>([]);
  readonly isLoading = signal(true);
  readonly errorMessage = signal('');

  ngOnInit(): void {
    this.loadProducts();
  }

  private loadProducts(): void {
    this.productsService.getAll().subscribe({
      next: (data) => {
        this.products.set(
          data.slice(0, 4).map((product) => ({
            ...product,
            displayImage: this.getProductImage(product),
            label: 'SÉLECTION EXCLUSIVE',
          }))
        );

        this.isLoading.set(false);
      },
      error: (error) => {
        console.error('Erreur de chargement des produits :', error);

        this.errorMessage.set(
          'Impossible de charger les produits pour le moment.'
        );

        this.isLoading.set(false);
      },
    });
  }

  private getProductImage(product: Product): string {
    const primaryImage = product.images?.find(image => image.isPrimary);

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
}
