
import { Component, HostListener, signal , inject } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { CartService } from '../../../core/services/cart';


@Component({
  selector: 'app-storefront-header',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './storefront-header.html',
  styleUrl: './storefront-header.scss',
})
export class StorefrontHeader {
  readonly menuOpen = signal(false);
  readonly isHidden = signal(false);
  readonly cartCount = inject(CartService).totalItems;

  private lastScrollY = 0;

  toggleMenu(): void {
    this.menuOpen.update((value) => !value);
  }

  closeMenu(): void {
    this.menuOpen.set(false);
  }

  @HostListener('window:scroll')
  onWindowScroll(): void {
    const currentScrollY = window.scrollY;
    const difference = currentScrollY - this.lastScrollY;

    if (this.menuOpen()) {
      this.isHidden.set(false);
      this.lastScrollY = currentScrollY;
      return;
    }

    if (currentScrollY < 80) {
      this.isHidden.set(false);
    } else if (difference > 6) {
      // Défilement vers le bas
      this.isHidden.set(true);
    } else if (difference < -6) {
      // Défilement vers le haut
      this.isHidden.set(false);
    }

    this.lastScrollY = currentScrollY;
  }
}
