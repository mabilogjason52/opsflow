"use client";

import { useEffect, useState } from "react";
import {
  API_URL,
  checkApiHealth,
  previewPrice,
  type PricePreviewResponse,
} from "@/lib/api";

const STRATEGIES = [
  { id: "Standard", label: "Standard (0% off)" },
  { id: "Bulk10", label: "Bulk Order (10% off at 10+ qty)" },
  { id: "Seasonal15", label: "Seasonal Promo (15% off)" },
];

export default function Home() {
  const [apiOnline, setApiOnline] = useState<boolean | null>(null);
  const [subtotal, setSubtotal] = useState("1000");
  const [quantity, setQuantity] = useState("10");
  const [strategy, setStrategy] = useState("Bulk10");
  const [result, setResult] = useState<PricePreviewResponse | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    checkApiHealth().then(setApiOnline);
  }, []);

  async function handleCalculate(e: React.FormEvent) {
    e.preventDefault();
    setLoading(true);
    setError(null);
    try {
      const data = await previewPrice(Number(subtotal), Number(quantity), strategy);
      setResult(data);
    } catch {
      setError(`Could not reach ${API_URL}/api/pricing/preview. Make sure the ASP.NET Core API is running.`);
    } finally {
      setLoading(false);
    }
  }

  return (
    <main className="min-h-screen bg-slate-950 text-slate-100 px-6 py-12">
      <div className="mx-auto max-w-5xl space-y-8">
        <header className="flex flex-col gap-4 border-b border-slate-800 pb-6 sm:flex-row sm:items-center sm:justify-between">
          <div>
            <p className="text-xs font-semibold uppercase tracking-widest text-sky-400">
              OpsFlow Platform
            </p>
            <h1 className="mt-1 text-3xl font-bold tracking-tight">
              Inventory, Order &amp; Analytics Dashboard
            </h1>
            <p className="mt-1 text-sm text-slate-400">
              ASP.NET Core 10 (Clean Architecture) · Next.js · SQL Server CTEs · Upstash Redis
            </p>
          </div>
          <div className="flex items-center gap-2 rounded-full border border-slate-700 bg-slate-900 px-4 py-2 text-sm">
            <span
              className={`h-2.5 w-2.5 rounded-full ${
                apiOnline === null
                  ? "bg-amber-400"
                  : apiOnline
                  ? "bg-emerald-400"
                  : "bg-rose-400"
              }`}
            />
            <span className="text-slate-300">
              API: {apiOnline === null ? "Checking..." : apiOnline ? "Online" : "Offline"}
            </span>
          </div>
        </header>

        <section className="grid gap-6 md:grid-cols-3">
          {[
            {
              title: "Clean Architecture",
              detail: "Domain, Application, Infrastructure & API separated with DI and xUnit tests.",
            },
            {
              title: "SQL Server CTEs",
              detail: "Recursive category tree + monthly revenue window functions via Dapper.",
            },
            {
              title: "GoF Design Patterns",
              detail: "Strategy pricing, Factory CSV/JSON export, and Redis Decorator caching.",
            },
          ].map((card) => (
            <div
              key={card.title}
              className="rounded-xl border border-slate-800 bg-slate-900/70 p-5"
            >
              <h2 className="font-semibold text-sky-300">{card.title}</h2>
              <p className="mt-2 text-sm text-slate-400">{card.detail}</p>
            </div>
          ))}
        </section>

        <section className="rounded-2xl border border-slate-800 bg-slate-900 p-6">
          <h2 className="text-xl font-semibold">
            Live Pricing Calculator{" "}
            <span className="text-sm font-normal text-slate-400">
              (GoF Strategy Pattern)
            </span>
          </h2>
          <p className="mt-1 text-sm text-slate-400">
            Calls <code className="rounded bg-slate-800 px-1.5 py-0.5 text-sky-300">POST /api/pricing/preview</code> on your ASP.NET Core backend.
          </p>

          <form onSubmit={handleCalculate} className="mt-6 grid gap-4 sm:grid-cols-4">
            <label className="space-y-1.5 text-sm">
              <span className="text-slate-300">Subtotal</span>
              <input
                type="number"
                min="0"
                step="0.01"
                value={subtotal}
                onChange={(e) => setSubtotal(e.target.value)}
                className="w-full rounded-lg border border-slate-700 bg-slate-950 px-3 py-2 text-slate-100 outline-none focus:border-sky-500"
              />
            </label>

            <label className="space-y-1.5 text-sm">
              <span className="text-slate-300">Total Qty</span>
              <input
                type="number"
                min="0"
                value={quantity}
                onChange={(e) => setQuantity(e.target.value)}
                className="w-full rounded-lg border border-slate-700 bg-slate-950 px-3 py-2 text-slate-100 outline-none focus:border-sky-500"
              />
            </label>

            <label className="space-y-1.5 text-sm">
              <span className="text-slate-300">Pricing Strategy</span>
              <select
                value={strategy}
                onChange={(e) => setStrategy(e.target.value)}
                className="w-full rounded-lg border border-slate-700 bg-slate-950 px-3 py-2 text-slate-100 outline-none focus:border-sky-500"
              >
                {STRATEGIES.map((s) => (
                  <option key={s.id} value={s.id}>
                    {s.label}
                  </option>
                ))}
              </select>
            </label>

            <div className="flex items-end">
              <button
                type="submit"
                disabled={loading}
                className="w-full rounded-lg bg-sky-500 px-4 py-2 font-medium text-slate-950 transition hover:bg-sky-400 disabled:opacity-60"
              >
                {loading ? "Calculating..." : "Preview Price"}
              </button>
            </div>
          </form>

          {error && (
            <p className="mt-4 rounded-lg border border-rose-800 bg-rose-950/60 px-4 py-3 text-sm text-rose-200">
              {error}
            </p>
          )}

          {result && (
            <div className="mt-6 grid gap-4 rounded-xl border border-slate-800 bg-slate-950 p-4 sm:grid-cols-4">
              <div>
                <p className="text-xs text-slate-400">Strategy Used</p>
                <p className="mt-1 font-semibold text-sky-300">{result.strategyUsed}</p>
              </div>
              <div>
                <p className="text-xs text-slate-400">Subtotal</p>
                <p className="mt-1 font-semibold">{result.subtotal.toFixed(2)}</p>
              </div>
              <div>
                <p className="text-xs text-slate-400">Discount</p>
                <p className="mt-1 font-semibold text-emerald-400">
                  -{result.discountAmount.toFixed(2)}
                </p>
              </div>
              <div>
                <p className="text-xs text-slate-400">Final Total</p>
                <p className="mt-1 text-lg font-bold">{result.totalAmount.toFixed(2)}</p>
              </div>
            </div>
          )}
        </section>
      </div>
    </main>
  );
}
