/// <reference path="../pix-components/events.ts" />

namespace CustomComponents {
    namespace CustomComponents.PricingHistoryGrid {
        export type PricingGridOptions = {
            title: string,
            emptyItems?: string
        }

        export interface DataItem {
            name: string,
            oldPrice: number,
            newPrice: number,
            dateChanged: string,
        }
    }

    export class PricingHistoryGrid {
        private _parentElement: HTMLDivElement;
        private _trackingData: CustomComponents.PricingHistoryGrid.DataItem[];
        private _title: string;
        private _emptyItems: string;

        private container: HTMLDivElement;
        private header: HTMLDivElement;
        private titleDiv: HTMLDivElement;

        private table: HTMLDivElement;
        private headingRow: HTMLDivElement;
        private itemHeading: HTMLDivElement;
        private oldPriceHeading: HTMLDivElement;
        private newPriceHeading: HTMLDivElement;
        private priceChangeHeading: HTMLDivElement;
        private dateChangedHeading: HTMLDivElement;

        private tableRows: HTMLDivElement;
        
        get hasRows(): boolean {
            return this.items.length > 0;
        }

        set items(data: CustomComponents.PricingHistoryGrid.DataItem[]) {
            this._trackingData = data;

            this.refresh();
        }

        get items() {
            return this._trackingData;
        }

        constructor(parent: any, params: CustomComponents.PricingHistoryGrid.PricingGridOptions) {
            this._parentElement = this.validateElement(parent);
            this._title = params.title;
            this._emptyItems = params.emptyItems ?? "No item pricing overrides";
            this.init();
        }


        private init(): void {

            this.container = document.createElement('div');
            this.container.className = 'item-table';
            this._parentElement.appendChild(this.container);

            this.header = document.createElement('div');
            this.header.className = "header";

            this.titleDiv = document.createElement('div');
            this.titleDiv.className = "title";
            this.titleDiv.innerHTML = this._title;
            this.header.appendChild(this.titleDiv);

            this.container.appendChild(this.header);
            
            this.table = document.createElement('div');
            this.table.className = "table";

            this.headingRow = document.createElement('div');
            this.headingRow.className = "heading";

            this.itemHeading = document.createElement('div');
            this.itemHeading.classList.add("column", "item");
            this.itemHeading.innerHTML = "Item";
            this.headingRow.appendChild(this.itemHeading);

            this.oldPriceHeading = document.createElement('div');
            this.oldPriceHeading.classList.add("column");
            this.oldPriceHeading.innerHTML = "Old Price";
            this.headingRow.appendChild(this.oldPriceHeading);

            this.newPriceHeading = document.createElement('div');
            this.newPriceHeading.classList.add("column");
            this.newPriceHeading.innerHTML = "New Price";
            this.headingRow.appendChild(this.newPriceHeading);
            
            this.priceChangeHeading = document.createElement('div');
            this.priceChangeHeading.classList.add("column");
            this.priceChangeHeading.innerHTML = "Price change (%)";
            this.headingRow.appendChild(this.priceChangeHeading);

            this.dateChangedHeading = document.createElement('div');
            this.dateChangedHeading.classList.add("column", "last");
            this.dateChangedHeading.innerHTML = "Date Changed";
            this.headingRow.appendChild(this.dateChangedHeading);

            this.table.appendChild(this.headingRow);

            this.tableRows = document.createElement('div');
            this.tableRows.className = "rows";

            this.table.appendChild(this.tableRows);

            this.container.appendChild(this.table);
        }

        private refresh(): void {
            while (this.tableRows.firstChild) {
                this.tableRows.removeChild(this.tableRows.firstChild);
            }

            let rowCount = 0;
            let dataLength = this._trackingData.length;
            let data = this._trackingData;

            let displayedRowCount = 0;

            for (; rowCount < dataLength; rowCount++) {
                let r = data[rowCount];

                displayedRowCount += 1;

                let row = document.createElement('div');
                row.className = "row";
                row.dataset.idx = rowCount.toString();

                if (rowCount % 2) {
                    row.classList.add("alt");
                }

                let numCols = 5;

                for (let colCount = 0; colCount < numCols; colCount++) {
                    let text = "";
                    let columnName = "";

                    switch (colCount){
                        case 0:
                            text = r.name.toString();
                            columnName = "item";
                            break;

                        case 1:
                            text = r.oldPrice.toFixed(2).toString();
                            columnName = "old-price";
                            break;

                        case 2:
                            text = r.newPrice.toFixed(2).toString();
                            columnName = "new-price";
                            break;
                            
                        case 3:
                            if (r.oldPrice === 0) {
                                text = "N/A";
                                columnName = "price-change";
                                break;
                            }
                            if (r.newPrice === 0) {
                                text = "N/A";
                                columnName = "price-change";
                                break;
                            }
                            let priceChange = r.newPrice - r.oldPrice;
                            let percentChange = (priceChange / r.oldPrice) * 100;
                            text = percentChange.toFixed(2).toString();
                            columnName = "price-change";
                            
                            break;

                        case 4:
                            text = r.dateChanged.toString();
                            columnName = "date-changed";
                            break;
                    }

                    let cell = document.createElement('div');
                    cell.className = "cell";
                    cell.classList.add(columnName);

                    let textNode = document.createTextNode(text);
                    cell.appendChild(textNode);

                    row.appendChild(cell);
                }

                this.tableRows.appendChild(row);
            }


            if (displayedRowCount === 0) { //blank row
                let row = document.createElement('div');
                row.className = "no-results";

                let text = document.createTextNode(this._emptyItems);
                row.appendChild(text);

                this.tableRows.appendChild(row);
            }
        }

        private validateElement(elm) {
            const element = (typeof elm === 'string' ? document.querySelector(elm) : elm);
            if (!element) {
                throw new Error('Could not find element');
            }
            if (element.tagName !== 'DIV') {
                throw new Error('Element isnt of type div');
            }
            return element;
        }
    }
}