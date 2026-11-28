
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-featured-products',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './featured-products.html',
  styleUrl: './featured-products.scss',
})
export class FeaturedProducts {
  readonly products = [
    {
      id: 1,
      name: 'Caftan Ivoire',
      category: 'CAFTANS',
      image: '/images/product-caftan-ivoire.jpg',
      label: 'COUP DE CŒUR',
    },
    {
      id: 2,
      name: 'Takchita Émeraude',
      category: 'TAKCHITAS',
      image: '/images/product-takchita-emerald.jpg',
      label: 'COLLECTION',
    },
    {
      id: 3,
      name: 'Caftan Champagne',
      category: 'CAFTANS',
      image: '/images/product-caftan-champagne.jpg',
      label: 'ÉLÉGANCE',
    },
    {
      id: 4,
      name: 'Djellaba Prestige',
      category: 'DJELLABAS',
      image: '/images/product-djellaba.jpg',
      label: 'TRADITION',
    },
  ];
}
