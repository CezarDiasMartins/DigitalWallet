import { inject, signal } from '@angular/core';
import { rxResource, toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { map, Observable, tap } from 'rxjs';
import { Page } from './services/wallet-api.service';

export function injectListagem<T>(load: (page: number, pageSize: number) => Observable<Page<T>>) {
  const route = inject(ActivatedRoute);
  const router = inject(Router);
  const info = router.currentNavigation()?.extras.info as
    { message: string; created?: boolean } | undefined;
  const message = signal(info?.message);
  let goToLast = info?.created;
  const pageSize = 10;
  const page = toSignal(
    route.queryParamMap.pipe(
      map((params) => {
        const number = Number(params.get('pagina'));
        return Number.isInteger(number) && number > 0 && (number - 1) * pageSize <= 2147483647
          ? number
          : 1;
      }),
    ),
    { requireSync: true },
  );

  const records = rxResource({
    params: () => page(),
    stream: ({ params }) =>
      load(params, pageSize).pipe(
        tap(({ totalData }) => {
          // A API ordena por ID crescente. Inclusões aparecem na última página.
          const last = Math.max(1, Math.ceil(totalData / pageSize));
          if ((goToLast || params > last) && last !== params) changePage(last, true);
          goToLast = false;
        }),
      ),
  });

  function changePage(number: number, replaceUrl = false): void {
    if (!replaceUrl) message.set(undefined);
    void router.navigate([], {
      relativeTo: route,
      queryParams: number > 1 ? { pagina: number } : {},
      replaceUrl,
    });
  }

  return { message, pageSize, page, records, changePage };
}