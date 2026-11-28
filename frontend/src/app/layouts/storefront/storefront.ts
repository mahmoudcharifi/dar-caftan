
import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { StorefrontHeader } from '../../shared/components/storefront-header/storefront-header';

@Component({
  selector: 'app-storefront',
  standalone: true,
  imports: [RouterOutlet, StorefrontHeader],
  templateUrl: './storefront.html',
  styleUrl: './storefront.scss',
})
export class Storefront {}
