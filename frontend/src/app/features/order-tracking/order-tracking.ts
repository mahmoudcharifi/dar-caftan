
import { Component, signal } from '@angular/core';

interface TrackingStep {
  title: string;
  description: string;
  completed: boolean;
  date?: string;
}

interface TrackingOrder {
  reference: string;
  customerName: string;
  orderDate: string;
  status: string;
  steps: TrackingStep[];
}

@Component({
  selector: 'app-order-tracking',
  standalone: true,
  imports: [],
  templateUrl: './order-tracking.html',
  styleUrl: './order-tracking.scss',
})
export class OrderTracking {
  readonly orderNumber = signal('');
  readonly phone = signal('');

  readonly order = signal<TrackingOrder | null>(null);
  readonly errorMessage = signal('');

  // Données temporaires pour tester l'interface.
  // Elles seront remplacées par les données de l'API ASP.NET Core.
  private readonly demoOrders: TrackingOrder[] = [
    {
      reference: 'DC-2026-0001',
      customerName: 'Client Test',
      orderDate: '28 novembre 2026',
      status: 'En préparation',
      steps: [
        {
          title: 'Commande reçue',
          description: 'Votre demande a bien été enregistrée.',
          completed: true,
          date: '28 novembre 2026',
        },
        {
          title: 'Commande confirmée',
          description: 'Votre commande a été confirmée.',
          completed: true,
          date: '28 novembre 2026',
        },
        {
          title: 'En préparation',
          description: 'Votre création est en cours de préparation.',
          completed: true,
          date: '28 novembre 2026',
        },
        {
          title: 'Expédiée',
          description: 'Votre commande sera bientôt expédiée.',
          completed: false,
        },
        {
          title: 'Livrée',
          description: 'Votre commande a été livrée.',
          completed: false,
        },
      ],
    },
  ];

  searchOrder(): void {
    this.errorMessage.set('');
    this.order.set(null);

    const reference = this.orderNumber().trim().toUpperCase();
    const phone = this.phone().replace(/\s/g, '');

    if (!reference || !phone) {
      this.errorMessage.set(
        'Veuillez saisir votre numéro de commande et votre téléphone.'
      );
      return;
    }

    if (!/^0[5-7]\d{8}$/.test(phone)) {
      this.errorMessage.set(
        'Veuillez saisir un numéro de téléphone marocain valide.'
      );
      return;
    }

    const foundOrder = this.demoOrders.find(
      item => item.reference === reference
    );

    if (!foundOrder) {
      this.errorMessage.set(
        'Aucune commande trouvée avec cette référence.'
      );
      return;
    }

    // Vérification temporaire du téléphone de démonstration.
    if (phone !== '0612345678') {
      this.errorMessage.set(
        'Le numéro de téléphone ne correspond pas à cette commande.'
      );
      return;
    }

    this.order.set(foundOrder);
  }

  resetSearch(): void {
    this.orderNumber.set('');
    this.phone.set('');
    this.order.set(null);
    this.errorMessage.set('');
  }
}
