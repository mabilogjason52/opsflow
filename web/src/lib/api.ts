export const API_URL = (process.env.NEXT_PUBLIC_API_URL ?? "http://localhost:5000").replace(/\/$/, "");

export interface CategoryTreeItem {
  id: number;
  name: string;
  depth: number;
  fullPath: string;
}

export interface MonthlyRevenueItem {
  revenueMonth: string;
  orderCount: number;
  revenue: number;
  runningTotal: number;
  prevMonthRevenue: number | null;
  moMGrowthPercent: number | null;
}

export interface PricePreviewResponse {
  strategyUsed: string;
  subtotal: number;
  discountAmount: number;
  totalAmount: number;
}

export async function checkApiHealth(): Promise<boolean> {
  try {
    const res = await fetch(`${API_URL}/health`, { cache: "no-store" });
    return res.ok;
  } catch {
    return false;
  }
}

export async function previewPrice(
  subtotal: number,
  totalQuantity: number,
  strategy: string
): Promise<PricePreviewResponse> {
  const res = await fetch(`${API_URL}/api/pricing/preview`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ subtotal, totalQuantity, strategy }),
  });

  if (!res.ok) {
    throw new Error(`API returned ${res.status}`);
  }

  return res.json();
}
