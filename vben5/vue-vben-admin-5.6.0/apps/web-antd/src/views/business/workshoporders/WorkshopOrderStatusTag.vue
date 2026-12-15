<script lang="ts" setup>
import type { WorkshopOrderStatus } from '@abp/core';

import { computed } from 'vue';

import { $t } from '@vben/locales';

import { WorkshopOrderStatus as OrderStatus } from '@abp/core';

interface Props {
  fallbackLabel?: string;
  status: WorkshopOrderStatus;
}

const props = defineProps<Props>();

const statusConfig: Record<
  WorkshopOrderStatus,
  { labelKey: string; toneClass: string }
> = {
  [OrderStatus.Draft]: {
    labelKey: 'TestWorkshop.WorkshopOrder:Draft',
    toneClass:
      'border-slate-200 bg-slate-50 text-slate-600 dark:border-slate-700 dark:bg-slate-800/60 dark:text-slate-300',
  },
  [OrderStatus.Testing]: {
    labelKey: 'TestWorkshop.WorkshopOrder:Testing',
    toneClass:
      'border-blue-200 bg-blue-50 text-blue-700 dark:border-blue-900 dark:bg-blue-950/40 dark:text-blue-300',
  },
  [OrderStatus.PendingReview]: {
    labelKey: 'TestWorkshop.WorkshopOrder:PendingReview',
    toneClass:
      'border-violet-200 bg-violet-50 text-violet-700 dark:border-violet-900 dark:bg-violet-950/40 dark:text-violet-300',
  },
  [OrderStatus.ReviewApproved]: {
    labelKey: 'TestWorkshop.WorkshopOrder:ReviewApproved',
    toneClass:
      'border-emerald-200 bg-emerald-50 text-emerald-700 dark:border-emerald-900 dark:bg-emerald-950/40 dark:text-emerald-300',
  },
  [OrderStatus.ReviewRejected]: {
    labelKey: 'TestWorkshop.WorkshopOrder:ReviewRejected',
    toneClass:
      'border-red-200 bg-red-50 text-red-700 dark:border-red-900 dark:bg-red-950/40 dark:text-red-300',
  },
  [OrderStatus.Cancelled]: {
    labelKey: 'TestWorkshop.WorkshopOrder:Cancelled',
    toneClass:
      'border-slate-200 bg-slate-100/80 text-slate-500 dark:border-slate-700 dark:bg-slate-800/50 dark:text-slate-400',
  },
};

const config = computed(() => statusConfig[props.status]);
const label = computed(() => {
  const labelKey = config.value?.labelKey;
  return labelKey ? $t(labelKey) : (props.fallbackLabel ?? '-');
});
</script>

<template>
  <span
    class="inline-flex items-center gap-1.5 whitespace-nowrap rounded-full border px-2.5 py-1 text-xs font-medium leading-none"
    :class="config?.toneClass"
  >
    <span aria-hidden="true" class="size-1.5 rounded-full bg-current"></span>
    {{ label }}
  </span>
</template>
