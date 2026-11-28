
import { Component, computed, signal , inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { CartService } from '../../core/services/cart';


interface Product {
  id: number;
  slug: string;
  name: string;
  category: string;
  reference: string;
  description: string;
  images: string[];
  sizes: string[];
  colors: { name: string; hex: string }[];
  label: string;
}

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './products.html',
  styleUrl: './products.scss',
})
export class Products {

  private readonly cartService = inject(CartService);

  
  readonly products: Product[] = [
    {
      id: 1,
      slug: 'caftan-ivoire',
      name: 'Caftan Ivoire',
      category: 'Caftans',
      reference: 'DC-001',
      description:
        'Une création raffinée qui célèbre le savoir-faire marocain. Ses finitions délicates et sa silhouette élégante en font une pièce idéale pour vos occasions spéciales.',
      images: ['/images/product-caftan-ivoire.jpg'],
      sizes: ['S', 'M', 'L', 'XL'],
      colors: [
        { name: 'Ivoire', hex: '#e8dfcc' },
        { name: 'Champagne', hex: '#c5a36b' },
      ],
      label: 'COUP DE CŒUR',
    },
    {
      id: 2,
      slug: 'takchita-emeraude',
      name: 'Takchita Émeraude',
      category: 'Takchitas',
      reference: 'DC-002',
      description:
        'Une takchita élégante inspirée de la tradition marocaine, avec une présence raffinée et des détails soignés.',
      images: ['/images/product-takchita-emerald.jpg'],
      sizes: ['S', 'M', 'L', 'XL'],
      colors: [
        { name: 'Émeraude', hex: '#07574f' },
        { name: 'Ivoire', hex: '#e8dfcc' },
      ],
      label: 'NOUVEAUTÉ',
    },
    {
      id: 3,
      slug: 'caftan-champagne',
      name: 'Caftan Champagne',
      category: 'Caftans',
      reference: 'DC-003',
      description:
        'Une pièce inspirée de la haute couture marocaine, pensée pour les moments où chaque détail compte.',
      images: ['/images/product-caftan-champagne.jpg'],
      sizes: ['S', 'M', 'L', 'XL'],
      colors: [
        { name: 'Champagne', hex: '#c5a36b' },
        { name: 'Ivoire', hex: '#e8dfcc' },
      ],
      label: 'ÉLÉGANCE',
    },
    {
      id: 4,
      slug: 'djellaba-prestige',
      name: 'Djellaba Prestige',
      category: 'Djellabas',
      reference: 'DC-004',
      description:
        'Une interprétation élégante de la djellaba marocaine, associant tradition et modernité.',
      images: ['/images/product-djellaba.jpg'],
      sizes: ['S', 'M', 'L', 'XL'],
      colors: [
        { name: 'Vert', hex: '#07574f' },
        { name: 'Ivoire', hex: '#e8dfcc' },
      ],
      label: 'TRADITION',
    },
  ];

  readonly slug = signal('');
  readonly selectedImage = signal(0);
  readonly selectedSize = signal('M');
  readonly selectedColor = signal('');
  readonly quantity = signal(1);

  readonly product = computed(
    () => this.products.find(item => item.slug === this.slug()) ?? null
  );

  constructor(private route: ActivatedRoute) {
    this.route.paramMap.subscribe(params => {
      this.slug.set(params.get('slug') ?? '');

      const product = this.products.find(
        item => item.slug === this.slug()
      );

      if (product) {
        this.selectedImage.set(0);
        this.selectedSize.set(product.sizes[0]);
        this.selectedColor.set(product.colors[0].name);
        this.quantity.set(1);
      }
    });
  }

  selectImage(index: number): void {
    this.selectedImage.set(index);
  }

  selectSize(size: string): void {
    this.selectedSize.set(size);
  }

  selectColor(color: string): void {
    this.selectedColor.set(color);
  }

  increaseQuantity(): void {
    this.quantity.update(value => value + 1);
  }

  decreaseQuantity(): void {
    this.quantity.update(value => Math.max(1, value - 1));
  }

  addToCart(): void {
    const product = this.product();

    if (!product) return;

    this.cartService.addItem(
      {
        id: product.id,
        slug: product.slug,
        name: product.name,
        image: product.images[0],
        size: this.selectedSize(),
        color: this.selectedColor(),
      },
      this.quantity()
    );

    console.log('Produit ajouté au panier avec succès !');
  }
}
