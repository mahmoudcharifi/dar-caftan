
import { Component } from '@angular/core';
import { HeroSection } from './components/hero-section/hero-section';
import { CreationsSection } from './components/creations-section/creations-section';
import { FeaturedProducts } from './components/featured-products/featured-products';


@Component({
  selector: 'app-home',
  standalone: true,
  imports: [HeroSection , CreationsSection , FeaturedProducts],
  templateUrl: './home.html',
  styleUrl: './home.scss',

})
export class Home {}
