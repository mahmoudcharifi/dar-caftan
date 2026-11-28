import { Routes } from '@angular/router';

export const routes: Routes = [
  // Public storefront
  {
    path: '',
    loadComponent: () =>
      import('./layouts/storefront/storefront').then(
        (m) => m.Storefront
      ),
    children: [
      {
        path: '',
        title: 'Accueil | DAR CAFTAN',
        loadComponent: () =>
          import('./features/home/home').then((m) => m.Home),
      },
      {
        path: 'shop',
        title: 'Boutique | DAR CAFTAN',
        loadComponent: () =>
          import('./features/shop/shop').then((m) => m.Shop),
      },
      {
        path: 'products/:slug',
        title: 'Produit | DAR CAFTAN',
        loadComponent: () =>
          import('./features/products/products').then((m) => m.Products),
      },
      {
        path: 'cart',
        title: 'Panier | DAR CAFTAN',
        loadComponent: () =>
          import('./features/cart/cart').then((m) => m.Cart),
      },
      {
        path: 'checkout',
        title: 'Commande | DAR CAFTAN',
        loadComponent: () =>
          import('./features/checkout/checkout').then((m) => m.Checkout),
      },
      {
        path: 'track-order',
        title: 'Suivi de commande | DAR CAFTAN',
        loadComponent: () =>
          import('./features/order-tracking/order-tracking').then(
            (m) => m.OrderTracking
          ),
      },
    ],
  },

  // Admin authentication
  {
    path: 'admin/login',
    title: 'Connexion administrateur | DAR CAFTAN',
    loadComponent: () =>
      import('./features/admin/auth/auth').then((m) => m.Auth),
  },

  // Admin dashboard
  {
    path: 'admin',
    loadComponent: () =>
      import('./layouts/admin/admin').then((m) => m.Admin),
    children: [
      {
        path: 'dashboard',
        title: 'Dashboard | DAR CAFTAN',
        loadComponent: () =>
          import('./features/admin/dashboard/dashboard').then(
            (m) => m.Dashboard
          ),
      },
    ],
  },

  // Unknown routes
  {
    path: '**',
    redirectTo: '',
  },
];
