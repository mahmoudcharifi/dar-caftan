
export interface Product {
  id: number;
  name: string;
  slug: string;
  reference: string;
  description: string;
  price: number;
  isCustomizable: boolean;
  isAvailable: boolean;
  isPublished: boolean;
  stockQuantity: number;
  categoryId: number;
  categoryName: string;
  createdAt: string;
  updatedAt: string | null;
  variants: ProductVariant[];
  images: ProductImage[];
}

export interface ProductVariant {
  id: number;
  size: string;
  color: string;
  sku: string | null;
  stockQuantity: number;
  isAvailable: boolean;
}

export interface ProductImage {
  id: number;
  imageUrl: string;
  altText: string | null;
  isPrimary: boolean;
  displayOrder: number;
}
