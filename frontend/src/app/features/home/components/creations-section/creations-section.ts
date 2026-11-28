
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-creations-section',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './creations-section.html',
  styleUrl: './creations-section.scss',
})
export class CreationsSection {
  readonly categories = [
    {
      name: 'Caftans',
      description: 'L’élégance intemporelle du savoir-faire marocain.',
      image: '/images/creation-caftan.jpeg',
      link: '/shop',
      number: '01',
    },
    {
      name: 'Takchitas',
      description: 'Des créations raffinées pour vos moments précieux.',
      image: '/images/creation-takchita.jpeg',
      link: '/shop',
      number: '02',
    },
    {
      name: 'Djellabas',
      description: 'La tradition marocaine dans toute sa modernité.',
      image: '/images/creation-djellaba.jpeg',
      link: '/shop',
      number: '03',
    },
  ];
}
