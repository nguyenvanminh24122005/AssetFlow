"use client";

import {
  FormEvent,
  useEffect,
  useMemo,
  useState,
} from "react";
import {
  ClipboardPlus,
  LoaderCircle,
  PackageCheck,
  X,
} from "lucide-react";
import {
  apiGet,
  apiPost,
} from "@/lib/api";
import type { Asset } from "@/types/dashboard";
import type { Employee } from "@/types/employees";
import type {
  AssetConditionValue,
  AssetHandover,
  CreateHandoverRequest,
  HandoverFormState,
} from "@/types/handovers";

type CreateHandoverModalProps = {
  open: boolean;
  onClose: () => void;
  onCreated: (handover: AssetHandover) => void;
};

type SelectedAssetState = {
  conditionAtHandover: AssetConditionValue;
  handoverNote: string;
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

function getCurrentLocalDate() {
  const now = new Date();

  const localDate = new Date(
    now.getTime() -
      now.getTimezoneOffset() * 60_000
  );

  return localDate.toISOString().slice(0, 10);
}

function createInitialForm(): HandoverFormState {
  return {
    handoverCode: "",
    employeeId: "",
    handoverDate: getCurrentLocalDate(),
    note: "",
  };
}

export default function CreateHandoverModal({
  open,
  onClose,
  onCreated,
}: CreateHandoverModalProps) {
  const [form, setForm] =
    useState<HandoverFormState>(
      createInitialForm()
    );

  const [employees, setEmployees] =
    useState<Employee[]>([]);

  const [assets, setAssets] =
    useState<Asset[]>([]);

  const [
    selectedAssets,
    setSelectedAssets,
  ] = useState<
    Record<number, SelectedAssetState>
  >({});

  const [loadingOptions, setLoadingOptions] =
    useState(false);

  const [submitting, setSubmitting] =
    useState(false);

  const [error, setError] = useState("");

  const selectedAssetCount = useMemo(
    () => Object.keys(selectedAssets).length,
    [selectedAssets]
  );

  useEffect(() => {
    if (!open) {
      return;
    }

    setForm(createInitialForm());
    setSelectedAssets({});
    setEmployees([]);
    setAssets([]);
    setError("");

    async function loadOptions() {
      setLoadingOptions(true);

      try {
        const [
          employeeData,
          assetData,
        ] = await Promise.all([
          apiGet<Employee[]>(
            "/api/employees?isActive=true"
          ),

          apiGet<Asset[]>(
            "/api/assets?status=Available"
          ),
        ]);

        setEmployees(
          employeeData.filter(
            (employee) => employee.isActive
          )
        );

        setAssets(
          assetData.filter(
            (asset) =>
              asset.status === "Available"
          )
        );
      } catch (error: unknown) {
        setError(
          error instanceof Error
            ? error.message
            : "Không thể tải nhân viên hoặc tài sản."
        );
      } finally {
        setLoadingOptions(false);
      }
    }

    void loadOptions();
  }, [open]);

  function updateFormField(
    field: keyof HandoverFormState,
    value: string
  ) {
    setForm((current) => ({
      ...current,
      [field]: value,
    }));
  }

  function toggleAsset(
    assetId: number,
    checked: boolean
  ) {
    setSelectedAssets((current) => {
      if (checked) {
        return {
          ...current,
          [assetId]: {
            conditionAtHandover: 2,
            handoverNote: "",
          },
        };
      }

      const next = {
        ...current,
      };

      delete next[assetId];

      return next;
    });
  }

  function updateAssetCondition(
    assetId: number,
    condition: AssetConditionValue
  ) {
    setSelectedAssets((current) => ({
      ...current,
      [assetId]: {
        ...current[assetId],
        conditionAtHandover: condition,
      },
    }));
  }

  function updateAssetNote(
    assetId: number,
    handoverNote: string
  ) {
    setSelectedAssets((current) => ({
      ...current,
      [assetId]: {
        ...current[assetId],
        handoverNote,
      },
    }));
  }

  function handleClose() {
    if (submitting) {
      return;
    }

    setForm(createInitialForm());
    setSelectedAssets({});
    setError("");
    onClose();
  }

  async function handleSubmit(
    event: FormEvent<HTMLFormElement>
  ) {
    event.preventDefault();
    setError("");

    const handoverCode = form.handoverCode
      .trim()
      .toUpperCase();

    if (!handoverCode) {
      setError(
        "Bạn chưa nhập mã phiếu bàn giao."
      );
      return;
    }

    if (!form.employeeId) {
      setError(
        "Bạn chưa chọn nhân viên nhận tài sản."
      );
      return;
    }

    if (!form.handoverDate) {
      setError(
        "Bạn chưa chọn ngày bàn giao."
      );
      return;
    }

    const selectedEntries =
      Object.entries(selectedAssets);

    if (selectedEntries.length === 0) {
      setError(
        "Phiếu bàn giao phải có ít nhất một tài sản."
      );
      return;
    }

    const request: CreateHandoverRequest = {
      handoverCode,
      employeeId: Number(form.employeeId),
      handoverDate: form.handoverDate,
      note: form.note.trim() || null,

      items: selectedEntries.map(
        ([assetId, selectedAsset]) => ({
          assetId: Number(assetId),

          conditionAtHandover:
            selectedAsset.conditionAtHandover,

          handoverNote:
            selectedAsset.handoverNote.trim() ||
            null,
        })
      ),
    };

    setSubmitting(true);

    try {
      const createdHandover =
        await apiPost<
          AssetHandover,
          CreateHandoverRequest
        >(
          "/api/asset-handovers",
          request
        );

      onCreated(createdHandover);
      setForm(createInitialForm());
      setSelectedAssets({});
      onClose();
    } catch (error: unknown) {
      setError(
        error instanceof Error
          ? error.message
          : "Không thể lập phiếu bàn giao."
      );
    } finally {
      setSubmitting(false);
    }
  }

  if (!open) {
    return null;
  }

  return (
    <div className="fixed inset-0 z-[100] flex items-center justify-center bg-slate-950/60 p-4">
      <div className="max-h-[94vh] w-full max-w-5xl overflow-y-auto rounded-2xl bg-white shadow-2xl">
        <header className="sticky top-0 z-20 flex items-center justify-between border-b border-slate-200 bg-white px-6 py-5">
          <div>
            <h2 className="text-xl font-bold text-slate-950">
              Lập phiếu bàn giao
            </h2>

            <p className="mt-1 text-sm text-slate-500">
              Chọn nhân viên và các tài sản cần
              bàn giao
            </p>
          </div>

          <button
            type="button"
            onClick={handleClose}
            disabled={submitting}
            className="rounded-xl p-2 text-slate-500 hover:bg-slate-100 disabled:opacity-60"
            aria-label="Đóng"
          >
            <X size={21} />
          </button>
        </header>

        <form
          onSubmit={handleSubmit}
          className="space-y-6 p-6"
        >
          <section className="grid gap-5 md:grid-cols-2">
            <label className="block space-y-2">
              <span className="text-sm font-semibold text-slate-700">
                Mã phiếu bàn giao *
              </span>

              <input
                required
                maxLength={50}
                value={form.handoverCode}
                onChange={(event) =>
                  updateFormField(
                    "handoverCode",
                    event.target.value
                  )
                }
                placeholder="Ví dụ: BG-2026-003"
                className="w-full rounded-xl border border-slate-200 px-4 py-3 text-sm uppercase outline-none focus:border-blue-500 focus:ring-2 focus:ring-blue-100"
              />

              <p className="text-xs text-slate-500">
                Mã phiếu phải duy nhất trong hệ
                thống.
              </p>
            </label>

            <label className="block space-y-2">
              <span className="text-sm font-semibold text-slate-700">
                Ngày bàn giao *
              </span>

              <input
                required
                type="date"
                value={form.handoverDate}
                onChange={(event) =>
                  updateFormField(
                    "handoverDate",
                    event.target.value
                  )
                }
                className="w-full rounded-xl border border-slate-200 px-4 py-3 text-sm outline-none focus:border-blue-500 focus:ring-2 focus:ring-blue-100"
              />
            </label>
          </section>

          <label className="block space-y-2">
            <span className="text-sm font-semibold text-slate-700">
              Nhân viên nhận tài sản *
            </span>

            <select
              required
              disabled={loadingOptions}
              value={form.employeeId}
              onChange={(event) =>
                updateFormField(
                  "employeeId",
                  event.target.value
                )
              }
              className="w-full rounded-xl border border-slate-200 bg-white px-4 py-3 text-sm outline-none focus:border-blue-500 focus:ring-2 focus:ring-blue-100 disabled:bg-slate-50"
            >
              <option value="">
                {loadingOptions
                  ? "Đang tải nhân viên..."
                  : "Chọn nhân viên"}
              </option>

              {employees.map((employee) => (
                <option
                  key={employee.id}
                  value={employee.id}
                >
                  {employee.employeeCode} -{" "}
                  {employee.fullName}
                  {employee.department
                    ? ` (${employee.department})`
                    : ""}
                </option>
              ))}
            </select>

            {!loadingOptions &&
              employees.length === 0 && (
                <p className="text-xs text-amber-700">
                  Không có nhân viên đang hoạt
                  động để bàn giao tài sản.
                </p>
              )}
          </label>

          <label className="block space-y-2">
            <span className="text-sm font-semibold text-slate-700">
              Ghi chú chung
            </span>

            <textarea
              rows={3}
              maxLength={1000}
              value={form.note}
              onChange={(event) =>
                updateFormField(
                  "note",
                  event.target.value
                )
              }
              placeholder="Ví dụ: Bàn giao thiết bị phục vụ công việc..."
              className="w-full resize-none rounded-xl border border-slate-200 px-4 py-3 text-sm outline-none focus:border-blue-500 focus:ring-2 focus:ring-blue-100"
            />
          </label>

          <section className="overflow-hidden rounded-2xl border border-slate-200">
            <div className="flex flex-wrap items-center justify-between gap-3 border-b border-slate-200 bg-slate-50 px-5 py-4">
              <div>
                <h3 className="font-bold text-slate-900">
                  Tài sản sẵn sàng
                </h3>

                <p className="mt-1 text-sm text-slate-500">
                  Chỉ hiển thị tài sản có trạng
                  thái Available
                </p>
              </div>

              <span className="rounded-full bg-blue-100 px-3 py-1 text-sm font-semibold text-blue-700">
                Đã chọn: {selectedAssetCount}
              </span>
            </div>

            {loadingOptions && (
              <div className="flex items-center justify-center gap-2 p-10 text-sm text-slate-500">
                <LoaderCircle
                  size={19}
                  className="animate-spin"
                />

                Đang tải tài sản...
              </div>
            )}

            {!loadingOptions &&
              assets.length === 0 && (
                <div className="p-10 text-center">
                  <PackageCheck
                    size={38}
                    className="mx-auto text-slate-300"
                  />

                  <p className="mt-3 font-semibold text-slate-700">
                    Không có tài sản sẵn sàng
                  </p>

                  <p className="mt-1 text-sm text-slate-500">
                    Hãy kiểm tra trạng thái tài
                    sản trong trang Quản lý tài
                    sản.
                  </p>
                </div>
              )}

            {!loadingOptions &&
              assets.length > 0 && (
                <div className="divide-y divide-slate-100">
                  {assets.map((asset) => {
                    const selected =
                      selectedAssets[asset.id];

                    return (
                      <article
                        key={asset.id}
                        className="p-5"
                      >
                        <div className="flex items-start gap-3">
                          <input
                            type="checkbox"
                            checked={Boolean(selected)}
                            onChange={(event) =>
                              toggleAsset(
                                asset.id,
                                event.target.checked
                              )
                            }
                            className="mt-1 h-5 w-5 rounded border-slate-300 accent-blue-600"
                          />

                          <div className="min-w-0 flex-1">
                            <div className="flex flex-wrap items-start justify-between gap-2">
                              <div>
                                <p className="font-semibold text-slate-900">
                                  {asset.assetCode} -{" "}
                                  {asset.name}
                                </p>

                                <p className="mt-1 text-xs text-slate-500">
                                  {asset.categoryName}
                                  {asset.brand
                                    ? ` · ${asset.brand}`
                                    : ""}
                                  {asset.model
                                    ? ` ${asset.model}`
                                    : ""}
                                </p>
                              </div>

                              <span className="rounded-full bg-emerald-100 px-3 py-1 text-xs font-semibold text-emerald-700">
                                Sẵn sàng
                              </span>
                            </div>

                            {selected && (
                              <div className="mt-4 grid gap-3 md:grid-cols-[180px_1fr]">
                                <label className="block space-y-2">
                                  <span className="text-xs font-semibold text-slate-600">
                                    Tình trạng bàn
                                    giao
                                  </span>

                                  <select
                                    value={
                                      selected.conditionAtHandover
                                    }
                                    onChange={(
                                      event
                                    ) =>
                                      updateAssetCondition(
                                        asset.id,
                                        Number(
                                          event
                                            .target
                                            .value
                                        ) as AssetConditionValue
                                      )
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

                                <label className="block space-y-2">
                                  <span className="text-xs font-semibold text-slate-600">
                                    Ghi chú tài sản
                                  </span>

                                  <input
                                    maxLength={500}
                                    value={
                                      selected.handoverNote
                                    }
                                    onChange={(
                                      event
                                    ) =>
                                      updateAssetNote(
                                        asset.id,
                                        event
                                          .target
                                          .value
                                      )
                                    }
                                    placeholder="Ví dụ: Máy hoạt động tốt, đầy đủ phụ kiện..."
                                    className="w-full rounded-xl border border-slate-200 px-3 py-2.5 text-sm outline-none focus:border-blue-500 focus:ring-2 focus:ring-blue-100"
                                  />
                                </label>
                              </div>
                            )}
                          </div>
                        </div>
                      </article>
                    );
                  })}
                </div>
              )}
          </section>

          {error && (
            <div className="rounded-xl border border-red-200 bg-red-50 p-4 text-sm text-red-700">
              {error}
            </div>
          )}

          <div className="sticky bottom-0 flex justify-end gap-3 border-t border-slate-200 bg-white pt-5">
            <button
              type="button"
              onClick={handleClose}
              disabled={submitting}
              className="rounded-xl border border-slate-200 px-5 py-2.5 text-sm font-semibold text-slate-700 hover:bg-slate-50 disabled:opacity-60"
            >
              Hủy
            </button>

            <button
              type="submit"
              disabled={
                submitting ||
                loadingOptions
              }
              className="flex items-center gap-2 rounded-xl bg-blue-600 px-5 py-2.5 text-sm font-semibold text-white hover:bg-blue-700 disabled:cursor-not-allowed disabled:opacity-60"
            >
              {submitting ? (
                <LoaderCircle
                  size={17}
                  className="animate-spin"
                />
              ) : (
                <ClipboardPlus size={17} />
              )}

              {submitting
                ? "Đang lập phiếu..."
                : "Lập phiếu nháp"}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}