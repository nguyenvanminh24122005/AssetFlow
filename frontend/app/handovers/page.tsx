"use client";

import {
  CheckCircle2,
  ClipboardList,
  Clock3,
  Plus,
  RefreshCw,
  RotateCcw,
  Search,
} from "lucide-react";
import {
  useCallback,
  useEffect,
  useMemo,
  useState,
} from "react";
import { apiGet } from "@/lib/api";
import CreateHandoverModal from "@/components/handovers/CreateHandoverModal";
import HandoverDetailModal from "@/components/handovers/HandoverDetailModal";
import type {
  AssetHandover,
  HandoverStatusFilter,
} from "@/types/handovers";

const statusLabels: Record<string, string> = {
  Draft: "Phiếu nháp",
  Completed: "Đã bàn giao",
  PartiallyReturned: "Đã trả một phần",
  Returned: "Đã trả toàn bộ",
  Cancelled: "Đã hủy",
};

const statusClasses: Record<string, string> = {
  Draft: "bg-amber-100 text-amber-700",
  Completed: "bg-blue-100 text-blue-700",
  PartiallyReturned: "bg-violet-100 text-violet-700",
  Returned: "bg-emerald-100 text-emerald-700",
  Cancelled: "bg-slate-200 text-slate-600",
};

function formatDate(value: string) {
  return new Intl.DateTimeFormat("vi-VN", {
    day: "2-digit",
    month: "2-digit",
    year: "numeric",
  }).format(new Date(value));
}

export default function HandoversPage() {
  const [handovers, setHandovers] =
    useState<AssetHandover[]>([]);

  const [keyword, setKeyword] = useState("");

  const [selectedStatus, setSelectedStatus] =
    useState<HandoverStatusFilter>("all");
  const [createModalOpen, setCreateModalOpen] =
    useState(false);
  const [
    selectedHandoverId,
    setSelectedHandoverId,
  ] = useState<number | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  const loadHandovers = useCallback(async () => {
    setLoading(true);
    setError("");

    try {
      const data = await apiGet<AssetHandover[]>(
        "/api/asset-handovers"
      );

      setHandovers(data);
    } catch (error: unknown) {
      setError(
        error instanceof Error
          ? error.message
          : "Không thể tải danh sách phiếu bàn giao."
      );
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    void loadHandovers();
  }, [loadHandovers]);

  const statistics = useMemo(() => {
    return {
      total: handovers.length,

      draft: handovers.filter(
        (handover) => handover.status === "Draft"
      ).length,

      active: handovers.filter(
        (handover) =>
          handover.status === "Completed" ||
          handover.status === "PartiallyReturned"
      ).length,

      returned: handovers.filter(
        (handover) => handover.status === "Returned"
      ).length,
    };
  }, [handovers]);

  const filteredHandovers = useMemo(() => {
    const normalizedKeyword = keyword
      .trim()
      .toLowerCase();

    return handovers.filter((handover) => {
      const matchesKeyword =
        normalizedKeyword.length === 0 ||
        handover.handoverCode
          .toLowerCase()
          .includes(normalizedKeyword) ||
        handover.employeeCode
          .toLowerCase()
          .includes(normalizedKeyword) ||
        handover.employeeName
          .toLowerCase()
          .includes(normalizedKeyword) ||
        handover.department
          ?.toLowerCase()
          .includes(normalizedKeyword);

      const matchesStatus =
        selectedStatus === "all" ||
        handover.status === selectedStatus;

      return Boolean(matchesKeyword && matchesStatus);
    });
  }, [handovers, keyword, selectedStatus]);

  return (
    <div className="space-y-6">
      <section className="flex flex-wrap items-center justify-between gap-4">
        <div>
          <h2 className="text-2xl font-bold text-slate-950">
            Phiếu bàn giao
          </h2>

          <p className="mt-1 text-sm text-slate-500">
            Quản lý quá trình cấp phát và thu hồi tài sản
          </p>
        </div>

        <button
          type="button"
          onClick={() =>
            setCreateModalOpen(true)
          }
          className="flex items-center gap-2 rounded-xl bg-blue-600 px-4 py-2.5 text-sm font-semibold text-white hover:bg-blue-700"
        >
          <Plus size={18} />
          Lập phiếu bàn giao
        </button>
      </section>

      {!loading && !error && (
        <section className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
          <article className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
            <div className="flex items-start justify-between">
              <div>
                <p className="text-sm text-slate-500">
                  Tổng số phiếu
                </p>

                <p className="mt-2 text-3xl font-bold text-slate-950">
                  {statistics.total}
                </p>
              </div>

              <div className="rounded-xl bg-blue-50 p-3 text-blue-700">
                <ClipboardList size={22} />
              </div>
            </div>
          </article>

          <article className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
            <div className="flex items-start justify-between">
              <div>
                <p className="text-sm text-slate-500">
                  Phiếu nháp
                </p>

                <p className="mt-2 text-3xl font-bold text-slate-950">
                  {statistics.draft}
                </p>
              </div>

              <div className="rounded-xl bg-amber-50 p-3 text-amber-700">
                <Clock3 size={22} />
              </div>
            </div>
          </article>

          <article className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
            <div className="flex items-start justify-between">
              <div>
                <p className="text-sm text-slate-500">
                  Đang bàn giao
                </p>

                <p className="mt-2 text-3xl font-bold text-slate-950">
                  {statistics.active}
                </p>
              </div>

              <div className="rounded-xl bg-violet-50 p-3 text-violet-700">
                <RotateCcw size={22} />
              </div>
            </div>
          </article>

          <article className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
            <div className="flex items-start justify-between">
              <div>
                <p className="text-sm text-slate-500">
                  Đã trả toàn bộ
                </p>

                <p className="mt-2 text-3xl font-bold text-slate-950">
                  {statistics.returned}
                </p>
              </div>

              <div className="rounded-xl bg-emerald-50 p-3 text-emerald-700">
                <CheckCircle2 size={22} />
              </div>
            </div>
          </article>
        </section>
      )}

      <section className="overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-sm">
        <div className="border-b border-slate-200 p-5">
          <div className="flex flex-wrap items-center gap-3">
            <div className="relative min-w-64 flex-1">
              <Search
                size={18}
                className="absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
              />

              <input
                value={keyword}
                onChange={(event) =>
                  setKeyword(event.target.value)
                }
                placeholder="Tìm mã phiếu, mã nhân viên hoặc họ tên..."
                className="w-full rounded-xl border border-slate-200 py-2.5 pl-10 pr-4 text-sm outline-none focus:border-blue-500 focus:ring-2 focus:ring-blue-100"
              />
            </div>

            <select
              value={selectedStatus}
              onChange={(event) =>
                setSelectedStatus(
                  event.target.value as HandoverStatusFilter
                )
              }
              className="rounded-xl border border-slate-200 bg-white px-4 py-2.5 text-sm text-slate-700 outline-none focus:border-blue-500 focus:ring-2 focus:ring-blue-100"
            >
              <option value="all">
                Tất cả trạng thái
              </option>

              <option value="Draft">
                Phiếu nháp
              </option>

              <option value="Completed">
                Đã bàn giao
              </option>

              <option value="PartiallyReturned">
                Đã trả một phần
              </option>

              <option value="Returned">
                Đã trả toàn bộ
              </option>

              <option value="Cancelled">
                Đã hủy
              </option>
            </select>

            <button
              type="button"
              onClick={() => void loadHandovers()}
              disabled={loading}
              className="flex items-center gap-2 rounded-xl border border-slate-200 px-4 py-2.5 text-sm font-semibold text-slate-700 hover:bg-slate-50 disabled:opacity-60"
            >
              <RefreshCw
                size={17}
                className={loading ? "animate-spin" : ""}
              />

              Làm mới
            </button>
          </div>
        </div>

        {error && (
          <div className="m-5 rounded-xl border border-red-200 bg-red-50 p-5 text-red-700">
            <p className="font-semibold">
              Không thể tải phiếu bàn giao
            </p>

            <p className="mt-1 text-sm">
              {error}
            </p>
          </div>
        )}

        {loading && !error && (
          <div className="p-12 text-center text-slate-500">
            Đang tải danh sách phiếu bàn giao...
          </div>
        )}

        {!loading && !error && (
          <>
            <div className="flex flex-wrap items-center justify-between gap-2 border-b border-slate-100 px-6 py-4">
              <p className="text-sm text-slate-500">
                Đang hiển thị{" "}
                <strong className="text-slate-900">
                  {filteredHandovers.length}
                </strong>{" "}
                trên{" "}
                <strong className="text-slate-900">
                  {handovers.length}
                </strong>{" "}
                phiếu
              </p>

              {(keyword || selectedStatus !== "all") && (
                <button
                  type="button"
                  onClick={() => {
                    setKeyword("");
                    setSelectedStatus("all");
                  }}
                  className="text-sm font-semibold text-blue-600 hover:text-blue-700"
                >
                  Xóa bộ lọc
                </button>
              )}
            </div>

            <div className="overflow-x-auto">
              <table className="w-full text-left">
                <thead>
                  <tr className="border-b bg-slate-50 text-xs uppercase tracking-wide text-slate-500">
                    <th className="px-6 py-4">
                      Mã phiếu
                    </th>

                    <th className="px-6 py-4">
                      Nhân viên
                    </th>

                    <th className="px-6 py-4">
                      Ngày bàn giao
                    </th>

                    <th className="px-6 py-4">
                      Tài sản
                    </th>

                    <th className="px-6 py-4">
                      Đã trả
                    </th>

                    <th className="px-6 py-4">
                      Trạng thái
                    </th>

                    <th className="px-6 py-4 text-right">
                      Thao tác
                    </th>
                  </tr>
                </thead>

                <tbody>
                  {filteredHandovers.map((handover) => (
                    <tr
                      key={handover.id}
                      className="border-b text-sm text-slate-700 last:border-0 hover:bg-slate-50"
                    >
                      <td className="px-6 py-4 font-semibold text-blue-700">
                        {handover.handoverCode}
                      </td>

                      <td className="px-6 py-4">
                        <p className="font-semibold text-slate-900">
                          {handover.employeeName}
                        </p>

                        <p className="mt-1 text-xs text-slate-500">
                          {handover.employeeCode}
                          {handover.department
                            ? ` · ${handover.department}`
                            : ""}
                        </p>
                      </td>

                      <td className="px-6 py-4">
                        {formatDate(handover.handoverDate)}
                      </td>

                      <td className="px-6 py-4">
                        {handover.totalAssets}
                      </td>

                      <td className="px-6 py-4">
                        {handover.returnedAssets}/
                        {handover.totalAssets}
                      </td>

                      <td className="px-6 py-4">
                        <span
                          className={[
                            "whitespace-nowrap rounded-full px-3 py-1 text-xs font-semibold",
                            statusClasses[handover.status] ??
                              "bg-slate-100 text-slate-700",
                          ].join(" ")}
                        >
                          {statusLabels[handover.status] ??
                            handover.status}
                        </span>
                      </td>

                      <td className="px-6 py-4 text-right">
                        <button
                          type="button"
                          onClick={() =>
                            setSelectedHandoverId(
                              handover.id
                            )
                          }
                          className="rounded-lg border border-slate-200 px-3 py-2 text-xs font-semibold text-blue-700 hover:border-blue-200 hover:bg-blue-50"
                        >
                          Chi tiết
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>

              {filteredHandovers.length === 0 && (
                <div className="p-12 text-center">
                  <ClipboardList
                    size={40}
                    className="mx-auto text-slate-300"
                  />

                  <p className="mt-3 font-semibold text-slate-700">
                    Không tìm thấy phiếu bàn giao
                  </p>

                  <p className="mt-1 text-sm text-slate-500">
                    Hãy thay đổi từ khóa hoặc trạng thái lọc.
                  </p>
                </div>
              )}
            </div>
          </>
        )}
      </section>

      <CreateHandoverModal
        open={createModalOpen}
        onClose={() =>
          setCreateModalOpen(false)
        }
        onCreated={(createdHandover) => {
          setHandovers((current) => [
            createdHandover,
            ...current,
          ]);
        }}
      />

      <HandoverDetailModal
        handoverId={selectedHandoverId}
        onClose={() =>
          setSelectedHandoverId(null)
        }
        onUpdated={(updatedHandover) => {
          setHandovers((current) =>
            current.map((handover) =>
              handover.id ===
              updatedHandover.id
                ? updatedHandover
                : handover
            )
          );
        }}
      />
    </div>
  );
}