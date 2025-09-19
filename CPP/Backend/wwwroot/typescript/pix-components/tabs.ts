/// <reference path="./events.ts" />

namespace PixComponents {

    namespace PixComponents.Tabs {
        export interface ITabSelectedEvent {
            SelectedTab: string;
        }

        export class TabSelectedEvent implements ITabSelectedEvent {
            constructor(tab: string) {
                this.SelectedTab = tab;
            }
            SelectedTab: string;
        }
    }

    export class Tabs {
        private parent: HTMLElement;

        constructor(parent) {
            this.parent = parent;

            this.init();
        }

        private init(): void {
            let tabs = this.parent.querySelectorAll("ul.nav-tabs > li");

            tabs.forEach((item, key) => {
                item.addEventListener("click", (evt) => {
                    evt.preventDefault();

                    let panes = document.querySelectorAll(".tab-pane");
                    panes.forEach(pane => {
                        pane.classList.remove("active");
                    });

                    tabs.forEach(element => {
                        element.classList.contains("active")
                            ? element.classList.remove("active")
                            : null;
                    });

                    item.classList.add("active");
                    let activePane = document.querySelector(item.querySelector("a").getAttribute("href"));
                    activePane.classList.add("active");

                    const tabEvent = new PixComponents.Tabs.TabSelectedEvent(activePane.id.substring(4));
                    this.fireTabSelectedEvent(tabEvent);
                });
            });
        };

        private fireTabSelectedEvent(event: PixComponents.Tabs.ITabSelectedEvent) {
            this.eventsDispatcher.fire(event);
        }

        private eventsDispatcher = new EventDispatcher<PixComponents.Tabs.ITabSelectedEvent>();
        public onTabSelected(handler: Handler<PixComponents.Tabs.ITabSelectedEvent>) {
            this.eventsDispatcher.subscribe(handler);
        }
    }
}