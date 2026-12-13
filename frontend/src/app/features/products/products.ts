
import { Component, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { DecimalPipe } from '@angular/common';

import { CartService } from '../../core/services/cart';
import { ProductsService } from '../../core/services/products';
import { Product, ProductVariant } from '../../core/models/product.model';

interface ProductDetail {
  id: number;
  slug: string;
  name: string;
  category: string;
  reference: string;
  description: string;
  price: number;
  images: string[];
  variants: ProductVariant[];
  sizes: string[];
  colors: { name: string; hex: string }[];
  label: string;
}

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [RouterLink, DecimalPipe],
  templateUrl: './products.html',
  styleUrl: './products.scss',
})
export class Products {

  private readonly cartService = inject(CartService);
  private readonly productsService = inject(ProductsService);
  private readonly route = inject(ActivatedRoute);

  readonly slug = signal('');
  readonly product = signal<ProductDetail | null>(null);

  readonly isLoading = signal(true);
  readonly errorMessage = signal('');

  readonly selectedImage = signal(0);
  readonly selectedSize = signal('');
  readonly selectedColor = signal('');
  readonly quantity = signal(1);

  constructor() {
    this.route.paramMap.subscribe(params => {
      const slug = params.get('slug') ?? '';

      this.slug.set(slug);
      this.loadProduct(slug);
    });
  }

  private loadProduct(slug: string): void {
    this.isLoading.set(true);
    this.errorMessage.set('');
    this.product.set(null);

    this.productsService.getBySlug(slug).subscribe({
      next: (data) => {
        if (!data) {
          this.isLoading.set(false);
          return;
        }

        const product = this.mapProduct(data);

        this.product.set(product);

        this.selectedImage.set(0);
        this.selectedSize.set(product.sizes[0] ?? '');
        this.selectedColor.set(product.colors[0]?.name ?? '');
        this.quantity.set(1);

        this.isLoading.set(false);
      },

      error: (error) => {
        console.error('Erreur de chargement du produit :', error);

        this.errorMessage.set(
          'Impossible de charger ce produit pour le moment.'
        );

        this.isLoading.set(false);
      },
    });
  }

  private mapProduct(data: Product): ProductDetail {
    const images = [...(data.images ?? [])]
      .sort((a, b) => a.displayOrder - b.displayOrder)
      .map(image => image.imageUrl);

    const variants = (data.variants ?? []).filter(
      variant => variant.isAvailable
    );

    const sizes = [...new Set(
      variants.map(variant => variant.size)
    )];

    const colorNames = [...new Set(
      variants.map(variant => variant.color)
    )];

    const colors = colorNames.map(name => ({
      name,
      hex: this.getColorHex(name),
    }));

    return {
      id: data.id,
      slug: data.slug,
      name: data.name,
      category: data.categoryName,
      reference: data.reference,
      description: data.description,
      price: data.price,
      images,
      variants,
      sizes,
      colors,
      label: 'SÉLECTION DAR CAFTAN',
    };
  }

  private getColorHex(color: string): string {
    const colors: Record<string, string> = {
      'Ivoire': '#e8dfcc',
      'Champagne': '#c5a36b',
      'Émeraude': '#07574f',
      'Vert': '#07574f',
      'Noir': '#252525',
      'Blanc': '#ffffff',
      'Rouge': '#a83232',
    };

    return colors[color] ?? '#c5a36b';
  }

  selectImage(index: number): void {
    this.selectedImage.set(index);
  }

  selectSize(size: string): void {
    this.selectedSize.set(size);
    this.quantity.set(1);
  }

  selectColor(color: string): void {
    this.selectedColor.set(color);
    this.quantity.set(1);
  }

  getSelectedVariant(): ProductVariant | undefined {
    const product = this.product();

    if (!product) return undefined;

    return product.variants.find(
      variant =>
        variant.size === this.selectedSize() &&
        variant.color === this.selectedColor()
    );
  }

  increaseQuantity(): void {
    const variant = this.getSelectedVariant();

    if (!variant) return;

    this.quantity.update(value =>
      Math.min(value + 1, variant.stockQuantity)
    );
  }

  decreaseQuantity(): void {
    this.quantity.update(value => Math.max(1, value - 1));
  }

    addToCart(): void {
    const product = this.product();
    const variant = this.getSelectedVariant();

    if (!product || !variant) return;

    if (
      variant.stockQuantity < this.quantity() ||
      variant.stockQuantity <= 0
    ) {
      return;
    }

    this.cartService.addItem(
      {
        id: product.id,
        slug: product.slug,
        name: product.name,
        image: product.images[0] ?? '',
        size: variant.size,
        color: variant.color,
        price: product.price,
        stockQuantity: variant.stockQuantity,
      },
      this.quantity()
    );

    console.log('Produit ajouté au panier avec succès !');
  }
}
