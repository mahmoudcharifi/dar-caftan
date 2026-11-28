
import { Component, HostListener, signal } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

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
