"use client";

import {
  useEffect,
  useState,
} from "react";
import {
  AlertTriangle,
  CheckCircle2,
  LoaderCircle,
  RotateCcw,
  X,
} from "lucide-react";
import {
  apiGet,
  apiPost,
} from "@/lib/api";
import type {
  AssetConditionValue,
  AssetHandover,
  HandoverItem,
  ReturnAssetRequest,
} from "@/types/handovers";

type HandoverDetailModalProps = {
  handoverId: number | null;
  onClose: () => void;
  onUpdated: (
    handover: AssetHandover
  ) => void;
};

type ReturnFormState = {
  conditionAtReturn: AssetConditionValue;
  returnNote: string;
};

const statusLabels: Record<
  string,
  string
> = {
  Draft: "Phiếu nháp",
  Completed: "Đã bàn giao",
  PartiallyReturned: "Đã trả một phần",
  Returned: "Đã trả toàn bộ",
  Cancelled: "Đã hủy",
};

const statusClasses: Record<
  string,
  string
> = {
  Draft:
    "bg-amber-100 text-amber-700",
  Completed:
    "bg-blue-100 text-blue-700",
  PartiallyReturned:
    "bg-violet-100 text-violet-700",
  Returned:
    "bg-emerald-100 text-emerald-700",
  Cancelled:
    "bg-slate-200 text-slate-600",
};

const conditionOptions: {
  value: AssetConditionValue;
  label: string;
}[] = [
  {
    value: 1,
    label: "Mới",
  },
  {
    value: 2,
    label: "Tốt",
  },
  {
    value: 3,
    label: "Khá",
  },
  {
    value: 4,
    label: "Hỏng",
  },
];

function formatDate(
  value: string | null
) {
  if (!value) {
    return "Chưa có";
  }

  return new Intl.DateTimeFormat(
    "vi-VN",
    {
      day: "2-digit",
      month: "2-digit",
      year: "numeric",
      hour: "2-digit",
      minute: "2-digit",
    }
  ).format(new Date(value));
}

function getInitialReturnForms(
  handover: AssetHandover
) {
  const forms: Record<
    number,
    ReturnFormState
  > = {};

  for (const item of handover.items) {
    forms[item.id] = {
      conditionAtReturn: 2,
      returnNote: "",
    };
  }

  return forms;
}

export default function HandoverDetailModal({
  handoverId,
  onClose,
  onUpdated,
}: HandoverDetailModalProps) {
  const [handover, setHandover] =
    useState<AssetHandover | null>(
      null
    );

  const [returnForms, setReturnForms] =
    useState<
      Record<number, ReturnFormState>
    >({});

  const [loading, setLoading] =
    useState(false);

  const [error, setError] =
    useState("");

  const [actionKey, setActionKey] =
    useState("");

  useEffect(() => {
    if (handoverId === null) {
      return;
    }

    let cancelled = false;

    setHandover(null);
    setReturnForms({});
    setError("");
    setLoading(true);

    async function loadHandover() {
      try {
        const data =
          await apiGet<AssetHandover>(
            `/api/asset-handovers/${handoverId}`
          );

        if (cancelled) {
          return;
        }

        setHandover(data);
        setReturnForms(
          getInitialReturnForms(data)
        );
      } catch (error: unknown) {
        if (cancelled) {
          return;
        }

        setError(
          error instanceof Error
            ? error.message
            : "Không thể tải chi tiết phiếu bàn giao."
        );
      } finally {
        if (!cancelled) {
          setLoading(false);
        }
      }
    }

    void loadHandover();

    return () => {
      cancelled = true;
    };
  }, [handoverId]);

  function applyUpdatedHandover(
    updated: AssetHandover
  ) {
    setHandover(updated);
    setReturnForms(
      getInitialReturnForms(updated)
    );
    onUpdated(updated);
  }

  async function handleConfirm() {
    if (!handover) {
      return;
    }

    const accepted = window.confirm(
      `Xác nhận bàn giao phiếu ${handover.handoverCode}? Tài sản sẽ chuyển sang trạng thái đang sử dụng.`
    );

    if (!accepted) {
      return;
    }

    setActionKey("confirm");
    setError("");

    try {
      const updated =
        await apiPost<
          AssetHandover,
          Record<string, never>
        >(
          `/api/asset-handovers/${handover.id}/confirm`,
          {}
        );

      applyUpdatedHandover(updated);
    } catch (error: unknown) {
      setError(
        error instanceof Error
          ? error.message
          : "Không thể xác nhận bàn giao."
      );
    } finally {
      setActionKey("");
    }
  }

  async function handleCancel() {
    if (!handover) {
      return;
    }

    const accepted = window.confirm(
      `Hủy phiếu ${handover.handoverCode}? Các tài sản đang giữ chỗ sẽ trở lại trạng thái sẵn sàng.`
    );

    if (!accepted) {
      return;
    }

    setActionKey("cancel");
    setError("");

    try {
      const updated =
        await apiPost<
          AssetHandover,
          Record<string, never>
        >(
          `/api/asset-handovers/${handover.id}/cancel`,
          {}
        );

      applyUpdatedHandover(updated);
    } catch (error: unknown) {
      setError(
        error instanceof Error
          ? error.message
          : "Không thể hủy phiếu bàn giao."
      );
    } finally {
      setActionKey("");
    }
  }

  function updateReturnForm(
    itemId: number,
    field: keyof ReturnFormState,
    value: string | AssetConditionValue
  ) {
    setReturnForms((current) => ({
      ...current,
      [itemId]: {
        ...current[itemId],
        [field]: value,
      },
    }));
  }

  async function handleReturn(
    item: HandoverItem
  ) {
    if (!handover) {
      return;
    }

    const form =
      returnForms[item.id] ?? {
        conditionAtReturn: 2,
        returnNote: "",
      };

    const accepted = window.confirm(
      `Xác nhận trả tài sản ${item.assetCode} - ${item.assetName}?`
    );

    if (!accepted) {
      return;
    }

    const request: ReturnAssetRequest = {
      conditionAtReturn:
        form.conditionAtReturn,

      returnNote:
        form.returnNote.trim() || null,
    };

    setActionKey(
      `return-${item.id}`
    );

    setError("");

    try {
      const updated =
        await apiPost<
          AssetHandover,
          ReturnAssetRequest
        >(
          `/api/asset-handovers/${handover.id}/items/${item.id}/return`,
          request
        );

      applyUpdatedHandover(updated);
    } catch (error: unknown) {
      setError(
        error instanceof Error
          ? error.message
          : "Không thể trả tài sản."
      );
    } finally {
      setActionKey("");
    }
  }

  if (handoverId === null) {
    return null;
  }

  const isBusy =
    actionKey.length > 0;

  const canConfirm =
    handover?.status === "Draft";

  const canCancel =
    handover?.status === "Draft";

  const canReturn =
    handover?.status ===
      "Completed" ||
    handover?.status ===
      "PartiallyReturned";

  return (
    <div className="fixed inset-0 z-[100] flex items-center justify-center bg-slate-950/60 p-4">
      <div className="max-h-[94vh] w-full max-w-5xl overflow-y-auto rounded-2xl bg-white shadow-2xl">
        <header className="sticky top-0 z-20 flex items-center justify-between border-b border-slate-200 bg-white px-6 py-5">
          <div>
            <h2 className="text-xl font-bold text-slate-950">
              Chi tiết phiếu bàn giao
            </h2>

            <p className="mt-1 text-sm text-slate-500">
              Theo dõi bàn giao và thu hồi
              tài sản
            </p>
          </div>

          <button
            type="button"
            onClick={onClose}
            disabled={isBusy}
            className="rounded-xl p-2 text-slate-500 hover:bg-slate-100 disabled:opacity-50"
            aria-label="Đóng"
          >
            <X size={21} />
          </button>
        </header>

        <div className="space-y-6 p-6">
          {loading && (
            <div className="flex items-center justify-center gap-2 py-16 text-slate-500">
              <LoaderCircle
                size={21}
                className="animate-spin"
              />

              Đang tải chi tiết phiếu...
            </div>
          )}

          {error && (
            <div className="rounded-xl border border-red-200 bg-red-50 p-4 text-sm text-red-700">
              {error}
            </div>
          )}

          {!loading && handover && (
            <>
              <section className="rounded-2xl border border-slate-200 bg-slate-50 p-5">
                <div className="flex flex-wrap items-start justify-between gap-4">
                  <div>
                    <p className="text-sm text-slate-500">
                      Mã phiếu
                    </p>

                    <h3 className="mt-1 text-2xl font-bold text-blue-700">
                      {handover.handoverCode}
                    </h3>
                  </div>

                  <span
                    className={[
                      "rounded-full px-3 py-1.5 text-sm font-semibold",
                      statusClasses[
                        handover.status
                      ] ??
                        "bg-slate-100 text-slate-700",
                    ].join(" ")}
                  >
                    {statusLabels[
                      handover.status
                    ] ?? handover.status}
                  </span>
                </div>

                <div className="mt-5 grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
                  <div>
                    <p className="text-xs font-semibold uppercase text-slate-500">
                      Nhân viên
                    </p>

                    <p className="mt-1 font-semibold text-slate-900">
                      {handover.employeeName}
                    </p>

                    <p className="mt-1 text-sm text-slate-500">
                      {handover.employeeCode}
                    </p>
                  </div>

                  <div>
                    <p className="text-xs font-semibold uppercase text-slate-500">
                      Phòng ban
                    </p>

                    <p className="mt-1 font-semibold text-slate-900">
                      {handover.department ??
                        "Chưa cập nhật"}
                    </p>
                  </div>

                  <div>
                    <p className="text-xs font-semibold uppercase text-slate-500">
                      Ngày bàn giao
                    </p>

                    <p className="mt-1 font-semibold text-slate-900">
                      {formatDate(
                        handover.handoverDate
                      )}
                    </p>
                  </div>

                  <div>
                    <p className="text-xs font-semibold uppercase text-slate-500">
                      Số lượng
                    </p>

                    <p className="mt-1 font-semibold text-slate-900">
                      {
                        handover.returnedAssets
                      }
                      /{handover.totalAssets}{" "}
                      tài sản đã trả
                    </p>
                  </div>
                </div>

                {handover.note && (
                  <div className="mt-5 rounded-xl bg-white p-4">
                    <p className="text-xs font-semibold uppercase text-slate-500">
                      Ghi chú
                    </p>

                    <p className="mt-2 text-sm text-slate-700">
                      {handover.note}
                    </p>
                  </div>
                )}
              </section>

              {handover.status ===
                "Draft" && (
                <div className="flex flex-wrap items-center justify-between gap-4 rounded-2xl border border-amber-200 bg-amber-50 p-5">
                  <div className="flex items-start gap-3">
                    <AlertTriangle
                      size={22}
                      className="mt-0.5 text-amber-600"
                    />

                    <div>
                      <p className="font-semibold text-amber-900">
                        Phiếu đang ở trạng
                        thái nháp
                      </p>

                      <p className="mt-1 text-sm text-amber-700">
                        Xác nhận để bàn giao
                        tài sản hoặc hủy để
                        giải phóng tài sản.
                      </p>
                    </div>
                  </div>

                  <div className="flex gap-3">
                    <button
                      type="button"
                      onClick={() =>
                        void handleCancel()
                      }
                      disabled={
                        isBusy ||
                        !canCancel
                      }
                      className="rounded-xl border border-red-200 bg-white px-4 py-2.5 text-sm font-semibold text-red-600 hover:bg-red-50 disabled:opacity-50"
                    >
                      {actionKey ===
                      "cancel"
                        ? "Đang hủy..."
                        : "Hủy phiếu"}
                    </button>

                    <button
                      type="button"
                      onClick={() =>
                        void handleConfirm()
                      }
                      disabled={
                        isBusy ||
                        !canConfirm
                      }
                      className="flex items-center gap-2 rounded-xl bg-blue-600 px-4 py-2.5 text-sm font-semibold text-white hover:bg-blue-700 disabled:opacity-50"
                    >
                      {actionKey ===
                      "confirm" ? (
                        <LoaderCircle
                          size={17}
                          className="animate-spin"
                        />
                      ) : (
                        <CheckCircle2
                          size={17}
                        />
                      )}

                      {actionKey ===
                      "confirm"
                        ? "Đang xác nhận..."
                        : "Xác nhận bàn giao"}
                    </button>
                  </div>
                </div>
              )}

              <section className="overflow-hidden rounded-2xl border border-slate-200">
                <div className="border-b border-slate-200 bg-slate-50 px-5 py-4">
                  <h3 className="font-bold text-slate-900">
                    Danh sách tài sản
                  </h3>

                  <p className="mt-1 text-sm text-slate-500">
                    Thông tin tình trạng khi
                    bàn giao và khi trả
                  </p>
                </div>

                <div className="divide-y divide-slate-100">
                  {handover.items.map(
                    (item) => {
                      const returnForm =
                        returnForms[
                          item.id
                        ] ?? {
                          conditionAtReturn:
                            2,
                          returnNote: "",
                        };

                      const returning =
                        actionKey ===
                        `return-${item.id}`;

                      return (
                        <article
                          key={item.id}
                          className="p-5"
                        >
                          <div className="flex flex-wrap items-start justify-between gap-3">
                            <div>
                              <p className="font-bold text-slate-900">
                                {
                                  item.assetCode
                                }{" "}
                                -{" "}
                                {
                                  item.assetName
                                }
                              </p>

                              <p className="mt-1 text-sm text-slate-500">
                                Serial:{" "}
                                {item.serialNumber ??
                                  "Không có"}
                              </p>
                            </div>

                            {item.isReturned ? (
                              <span className="rounded-full bg-emerald-100 px-3 py-1 text-xs font-semibold text-emerald-700">
                                Đã trả
                              </span>
                            ) : (
                              <span className="rounded-full bg-blue-100 px-3 py-1 text-xs font-semibold text-blue-700">
                                Đang bàn giao
                              </span>
                            )}
                          </div>

                          <div className="mt-4 grid gap-4 sm:grid-cols-2">
                            <div className="rounded-xl bg-slate-50 p-4">
                              <p className="text-xs font-semibold uppercase text-slate-500">
                                Khi bàn giao
                              </p>

                              <p className="mt-2 font-semibold text-slate-900">
                                {
                                  item.conditionAtHandover
                                }
                              </p>

                              <p className="mt-1 text-sm text-slate-500">
                                {item.handoverNote ??
                                  "Không có ghi chú"}
                              </p>
                            </div>

                            {item.isReturned && (
                              <div className="rounded-xl bg-emerald-50 p-4">
                                <p className="text-xs font-semibold uppercase text-emerald-700">
                                  Khi trả
                                </p>

                                <p className="mt-2 font-semibold text-slate-900">
                                  {item.conditionAtReturn ??
                                    "Chưa cập nhật"}
                                </p>

                                <p className="mt-1 text-sm text-slate-600">
                                  {item.returnNote ??
                                    "Không có ghi chú"}
                                </p>

                                <p className="mt-2 text-xs text-slate-500">
                                  Trả lúc:{" "}
                                  {formatDate(
                                    item.returnedAt
                                  )}
                                </p>
                              </div>
                            )}
                          </div>

                          {canReturn &&
                            !item.isReturned && (
                              <div className="mt-5 grid gap-3 rounded-xl border border-blue-100 bg-blue-50 p-4 md:grid-cols-[180px_1fr_auto] md:items-end">
                                <label className="space-y-2">
                                  <span className="text-xs font-semibold text-slate-700">
                                    Tình trạng khi
                                    trả
                                  </span>

                                  <select
                                    value={
                                      returnForm.conditionAtReturn
                                    }
                                    onChange={(
                                      event
                                    ) =>
                                      updateReturnForm(
                                        item.id,
                                        "conditionAtReturn",
                                        Number(
                                          event
                                            .target
                                            .value
                                        ) as AssetConditionValue
                                      )
                                    }
                                    disabled={
                                      isBusy
                                    }
                                    className="w-full rounded-xl border border-slate-200 bg-white px-3 py-2.5 text-sm outline-none focus:border-blue-500 focus:ring-2 focus:ring-blue-100"
                                  >
                                    {conditionOptions.map(
                                      (
                                        condition
                                      ) => (
                                        <option
                                          key={
                                            condition.value
                                          }
                                          value={
                                            condition.value
                                          }
                                        >
                                          {
                                            condition.label
                                          }
                                        </option>
                                      )
                                    )}
                                  </select>
                                </label>

                                <label className="space-y-2">
                                  <span className="text-xs font-semibold text-slate-700">
                                    Ghi chú trả
                                    tài sản
                                  </span>

                                  <input
                                    maxLength={
                                      500
                                    }
                                    value={
                                      returnForm.returnNote
                                    }
                                    onChange={(
                                      event
                                    ) =>
                                      updateReturnForm(
                                        item.id,
                                        "returnNote",
                                        event
                                          .target
                                          .value
                                      )
                                    }
                                    disabled={
                                      isBusy
                                    }
                                    placeholder="Ví dụ: Thiết bị hoạt động tốt..."
                                    className="w-full rounded-xl border border-slate-200 bg-white px-3 py-2.5 text-sm outline-none focus:border-blue-500 focus:ring-2 focus:ring-blue-100"
                                  />
                                </label>

                                <button
                                  type="button"
                                  onClick={() =>
                                    void handleReturn(
                                      item
                                    )
                                  }
                                  disabled={
                                    isBusy
                                  }
                                  className="flex items-center justify-center gap-2 rounded-xl bg-emerald-600 px-4 py-2.5 text-sm font-semibold text-white hover:bg-emerald-700 disabled:opacity-50"
                                >
                                  {returning ? (
                                    <LoaderCircle
                                      size={
                                        17
                                      }
                                      className="animate-spin"
                                    />
                                  ) : (
                                    <RotateCcw
                                      size={
                                        17
                                      }
                                    />
                                  )}

                                  {returning
                                    ? "Đang trả..."
                                    : "Trả tài sản"}
                                </button>
                              </div>
                            )}
                        </article>
                      );
                    }
                  )}
                </div>
              </section>

              <div className="flex justify-end border-t border-slate-200 pt-5">
                <button
                  type="button"
                  onClick={onClose}
                  disabled={isBusy}
                  className="rounded-xl border border-slate-200 px-5 py-2.5 text-sm font-semibold text-slate-700 hover:bg-slate-50 disabled:opacity-50"
                >
                  Đóng
                </button>
              </div>
            </>
          )}
        </div>
      </div>
    </div>
  );
}