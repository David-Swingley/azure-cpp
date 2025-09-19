
/// <reference path="./events.ts" />

namespace PixComponents {

    namespace PixComponents.Grid {
        export interface IColumn {
            name: string;
            data: string;
            dataType?: string;
            sortable: boolean;
            drawCustom?: boolean;
            drawCustomCallback?: (data: any) => HTMLElement;
            filterable: boolean;
            width?: number;
            cssClass?: string;
            [propName: string]: any;
            order?: number;
            sortOrder?: number;
            customSortField?: string;
            align?: string;

        }

        export interface IRowSelectedEvent {
            id: any;
            rowIdx: number;
            colIdx: number;
        }

        export class RowSelectedEvent implements IRowSelectedEvent {
            constructor(id: string, rowIdx: number, colIdx: number) {
                this.id = id;
                this.rowIdx = rowIdx;
                this.colIdx = colIdx;
            }
            id: any;
            rowIdx: number;
            colIdx: number;
        }
    }

    export class Grid {

        private parentElement: HTMLDivElement;
        public _columns: PixComponents.Grid.IColumn[];
        private _data: any[];
        private _sortedData: any[];
        public keyField: string;
        public highlightRow: boolean;
        private table: HTMLDivElement;

        private currentlySelectedRow: HTMLDivElement;
        private draggingColumn: HTMLDivElement;

        set columns(columns: PixComponents.Grid.IColumn[]) {

            for (let i = 0; i < columns.length; i++) {
                if (columns[i].dataType == null) {
                    columns[i].dataType = "string";
                }

                if (columns[i].sortOrder == null) {
                    columns[i].sortOrder = -1;
                }
            }

            columns.sort(this.compareValues('order',null,1,"number"));

            let spacer = {
                name: "--spacer",
                data: "",
                sortable: false,
                filterable: false,
                cssClass: "--spacer"
            };

            columns.push(spacer);

            this._columns = columns;
        }

        set data(data: any[]) {
            this._data = data;
            this._sortedData = [...data];

            let selectedColumn = this._columns.find(x => x.sortOrder > 0);
            this.sortData(selectedColumn);

            this.currentlySelectedRow = null;

            this.redraw();
        }

        constructor(parent: any) {
            this.parentElement = this.validateElement(parent);
            this.highlightRow = true;

            this.init();
        }

        private sortData(selectedColumn: PixComponents.Grid.IColumn, updateOrder = false) {
            if (selectedColumn != null && selectedColumn.name != "--spacer" && selectedColumn.sortable) {
                let property = selectedColumn.data;
                let subProperty = null;

                if (selectedColumn.data.indexOf(".") > 0) {
                    let idx = selectedColumn.data.indexOf(".");
                    property = selectedColumn.data.substring(0, idx);
                    subProperty = selectedColumn.data.substring(idx + 1);
                }

                for (let cols of this._columns) {
                    if (cols != selectedColumn)
                        cols.sortOrder = -1;
                }

                if (selectedColumn.customSortField != null) {
                    property = selectedColumn.customSortField;
                }

                if (updateOrder) {
                    if (selectedColumn.sortOrder == -1) {
                        selectedColumn.sortOrder = 1;
                    }
                    else if (selectedColumn.sortOrder == 1) {
                        selectedColumn.sortOrder = 2
                    }
                    else {
                        selectedColumn.sortOrder = -1;
                    }
                }

                if (selectedColumn.sortOrder == -1) {
                    this._sortedData = [...this._data];
                }
                else {
                    this._sortedData.sort(this.compareValues(property, subProperty, selectedColumn.sortOrder, selectedColumn.dataType));
                }
            }
        }

        private compareValues(prop, subProp = null, order = 1, type = "string") {
            return function (a, b) {


                let varA = null;
                let varB = null;

                if (subProp == null) {
                    if (a[prop] == undefined || b[prop] == undefined) {
                        // property doesn't exist on either object
                        return 0;
                    }

                    if (type == 'string') {
                        varA = a[prop].toString().toUpperCase();
                        varB = b[prop].toString().toUpperCase();
                    }
                    else {
                        varA = a[prop];
                        varB = b[prop];
                    }
                }
                else {
                    if (a[prop][subProp] == undefined || b[prop][subProp] == undefined) {
                        // property doesn't exist on either object
                        return 0;
                    }
                    if (type == 'string') {
                        varA = a[prop][subProp].toString().toUpperCase();
                        varB = b[prop][subProp].toString().toUpperCase();
                    }
                    else {
                        varA = a[prop][subProp];
                        varB = b[prop][subProp];
                    }
                }

                //const varA = (typeof a[key] === 'string') ?
                //    a[key].toUpperCase() : a[key];
                //const varB = (typeof b[key] === 'string') ?
                //    b[key].toUpperCase() : b[key];

                let comparison = 0;
                if (varA > varB) {
                    comparison = 1;
                } else if (varA < varB) {
                    comparison = -1;
                }
                return (
                    (order == 2) ? (comparison * -1) : comparison
                );
            };
        }

        private init(): void {
            this.table = document.createElement('div');
            this.table.className = 'data-table';
            this.parentElement.appendChild(this.table);

            this.table.addEventListener("click", (evt) => {
                evt.preventDefault();

                let item = evt.target as HTMLElement;


                let column = item.closest(".col") as HTMLDivElement;
                if (column != null) {
                    let header = item.closest(".header") as HTMLDivElement;
                    if (header != null) {
                        let children = header.children;
                        let i = children.length - 1;
                        let colIdx = 0;
                        for (; i >= 0; i--) {
                            if (column == children[i]) {
                                colIdx = i;
                                break;
                            }
                        }

                        let selectedColumn = this._columns[colIdx]
                        if (selectedColumn != null && selectedColumn.name != "--spacer" && selectedColumn.sortable) {

                            let selectedId = -1;
                            if (this.currentlySelectedRow != null) {
                                selectedId = parseInt(this.currentlySelectedRow.dataset.id);
                            }

                            this.sortData(selectedColumn, true);
                            this.redraw();

                            if (this.highlightRow && selectedId >= 0) {
                                let shouldBeSelectedRow = document.querySelector(".data-table > .rows > .row[data-id='" + selectedId + "']") as HTMLDivElement;
                                if (shouldBeSelectedRow != null) {
                                    shouldBeSelectedRow.classList.add("selected");
                                    this.currentlySelectedRow = shouldBeSelectedRow;
                                }
                            }
                        }
                    }
                    return;
                }

                let cell = item.closest(".cell") as HTMLDivElement;
                let row = item.closest(".row") as HTMLDivElement;
                if (row != null) {
                    let children = row.children;
                    let i = children.length - 1;
                    let colIdx = 0;
                    for (; i >= 0; i--) {
                        if (cell == children[i]) {
                            colIdx = i;
                            break;
                        }
                    }


                    if (this.currentlySelectedRow != null) {
                        this.currentlySelectedRow.classList.remove("selected");
                    }
                    this.currentlySelectedRow = row;

                    if (this.highlightRow) {
                        row.classList.add("selected");
                    }

                    const rowSelectedEvent = new PixComponents.Grid.RowSelectedEvent(row.dataset.id, parseInt(row.dataset.idx), colIdx);
                    this.fireRowSelected(rowSelectedEvent);
                    return;
                }

            });


            this.table.addEventListener("dblclick", (evt) => {
                evt.preventDefault();

                let item = evt.target as HTMLElement;

                let cell = item.closest(".cell") as HTMLDivElement;
                let row = item.closest(".row") as HTMLDivElement;
                if (row != null) {
                    let children = row.children;
                    let i = children.length - 1;
                    let colIdx = 0;
                    for (; i >= 0; i--) {
                        if (cell == children[i]) {
                            colIdx = i;
                            break;
                        }
                    }
                    const rowSelectedEvent = new PixComponents.Grid.RowSelectedEvent(row.dataset.id, parseInt(row.dataset.idx), colIdx);
                    this.fireRowDoubleClicked(rowSelectedEvent);
                    return;
                }

            });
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


        private rowSelectedEventsDispatcher = new EventDispatcher<PixComponents.Grid.IRowSelectedEvent>();
        private fireRowSelected(event: PixComponents.Grid.IRowSelectedEvent) {
            this.rowSelectedEventsDispatcher.fire(event);
        }

        public onRowSelected(handler: Handler<PixComponents.Grid.IRowSelectedEvent>) {
            this.rowSelectedEventsDispatcher.subscribe(handler);
        }

        private rowDoubleClickedEventsDispatcher = new EventDispatcher<PixComponents.Grid.IRowSelectedEvent>();
        private fireRowDoubleClicked(event: PixComponents.Grid.IRowSelectedEvent) {
            this.rowDoubleClickedEventsDispatcher.fire(event);
        }

        public onRowDoubleClicked(handler: Handler<PixComponents.Grid.IRowSelectedEvent>) {
            this.rowDoubleClickedEventsDispatcher.subscribe(handler);
        }

        private redraw(): void {
            while (this.table.firstChild) {
                this.table.removeChild(this.table.firstChild);
            }

            let headerRow = document.createElement('div');
            headerRow.className = 'header';

            let colCount = 0;
            let colLength = this._columns.length;

            for (colCount = 0; colCount < colLength; colCount++) {
                let c = this._columns[colCount];

                let column = document.createElement('div');
                let text = document.createTextNode(c.name);
                column.className = 'col';

                if (c.cssClass != null) {
                    column.classList.add(c.cssClass);
                }

                if (c.align != null) {
                    if (c.align == "center") {
                        column.classList.add("c");
                    }
                    else if (c.align == "right") {
                        column.classList.add("r");
                    }
                }
                column.dataset.idx = colCount.toString();

                if (c.sortOrder >= 0) {
                    let icon = document.createElement('span');
                    icon.className = 'sort-icon';
                    let svg = document.createElementNS('http://www.w3.org/2000/svg', 'svg')
                    let use = document.createElementNS('http://www.w3.org/2000/svg', 'use');

                    if (c.sortOrder == 1)
                        use.setAttributeNS('http://www.w3.org/1999/xlink', 'xlink:href', '/images/icons.svg#caret-down');
                    else
                        use.setAttributeNS('http://www.w3.org/1999/xlink', 'xlink:href', '/images/icons.svg#caret-up');

                    svg.appendChild(use);
                    icon.appendChild(svg);
                    column.appendChild(icon);
                }

                //if (c[colCount].width) {
                //    column.style.flex = "0 0 " + c[colCount].width + "px";
                //}
                //else {
                //    column.style.flex = "1 1 auto";
                //}

                if (c.name != "--spacer") {
                    column.appendChild(text);

                    column.setAttribute("draggable", "true");
                    column.classList.add("draggable");
                    column.addEventListener('dragstart', evt => this.handleMouseDown(evt));
                    column.addEventListener('dragend', evt => this.handleMouseUp(evt));
                    //column.addEventListener('dragenter', this.handleDragEnter, false);
                    //column.addEventListener('dragover', this.handleDragOver, false);
                    //column.addEventListener('dragleave', this.handleDragLeave, false);
                    //column.addEventListener('drop', this.handleDrop, false);
                    //column.addEventListener('dragend', this.handleDragEnd, false);
                }

                headerRow.appendChild(column);
            }
            this.table.appendChild(headerRow);

            let rows = document.createElement('div');
            rows.className = 'rows';

            let rowCount = 0;
            let dataLength = this._sortedData.length;
            let data = this._sortedData;

            if (dataLength === 0) { //blank row
                let row = document.createElement('div');
                row.className = "no-results";

                let text = document.createTextNode("No results to display");
                row.appendChild(text);

                rows.appendChild(row);
            }
            else {
                for (; rowCount < dataLength; rowCount++) {
                    let r = data[rowCount];

                    let row = document.createElement('div');
                    row.className = "row";
                    row.dataset.idx = rowCount.toString();

                    if (this.keyField != "") {
                        row.dataset.id = r[this.keyField];
                    }

                    if (rowCount % 2) {
                        row.classList.add("alt");
                    }

                    for (colCount = 0; colCount < colLength - 1; colCount++) {
                        let c = this._columns[colCount];

                        let cell = document.createElement('div');
                        cell.className = "cell";

                        if (c.drawCustom) {
                            cell.appendChild(c.drawCustomCallback(r[c.data]));
                        }
                        else {
                            let textValue = null;
                            if (c.data.indexOf(".") > 0) {
                                let idx = c.data.indexOf(".");
                                let parent = c.data.substring(0, idx);
                                let child = c.data.substring(idx + 1);
                                textValue = r[parent][child];
                            }
                            else {
                                textValue = r[c.data];
                            }
                            if (textValue != null) {
                                let text = document.createTextNode(textValue);
                                cell.appendChild(text);
                            }
                        }

                        if (c.cssClass != null) {
                            cell.classList.add(c.cssClass);
                        }

                        if (c.align != null) {
                            if (c.align == "center") {
                                cell.classList.add("c");
                            }
                            else if (c.align == "right") {
                                cell.classList.add("r");
                            }
                        }
                        //if (c.width) {
                        //    div.style.flex = "0 0 " + c.width + "px";
                        //}
                        //else {
                        //    div.style.flex = "1 1 auto";
                        //}
                        row.appendChild(cell);
                    }

                    rows.appendChild(row);
                }
            }
            this.table.appendChild(rows);


            let footerRow = document.createElement('div');
            footerRow.className = 'footer';

            let div = document.createElement('div');
            let text = document.createTextNode(this._data.length.toString() + " row(s) returned");
            div.appendChild(text);

            footerRow.appendChild(div);
            this.table.appendChild(footerRow);

            this.table.style.display = "block";
        }

        private handleMouseUp(evt: MouseEvent): void {
            this.draggingColumn.remove();
        }

        private handleMouseDown(evt: MouseEvent): void {
            let currentDroppable = null;

            let original = evt.target as HTMLDivElement;
            original.classList.add("moving");
            let col = original.cloneNode(true) as HTMLDivElement;
            this.draggingColumn = col;

            col.style.width = window.getComputedStyle(original, null).getPropertyValue('width');
            col.style.height = window.getComputedStyle(original, null).getPropertyValue('height');
            col.style.opacity = "0.5";
            //const styles = window.getComputedStyle(original);
            //if (styles.cssText !== '') {
            //    col.style.cssText = styles.cssText;
            //} else {
            //    const cssText = Object.values(styles).reduce(
            //        (css, propertyName) =>
            //            `${css}${propertyName}:${styles.getPropertyValue(
            //                propertyName
            //            )};`
            //    );

            //    col.style.cssText = cssText
            //}

            original.classList.remove("moving");

            let shiftX = evt.clientX - original.getBoundingClientRect().left;
            let shiftY = evt.clientY - original.getBoundingClientRect().top;


            col.style.position = 'absolute';
            col.style.zIndex = '1000';
            document.body.append(col);

            moveAt(evt.pageX, evt.pageY);

            function moveAt(pageX, pageY) {
                col.style.left = pageX - shiftX + 'px';
                col.style.top = pageY - shiftY + 'px';
            }

            function onMouseMove(event) {
                moveAt(event.pageX, event.pageY);

                col.hidden = true;
                let elemBelow = document.elementFromPoint(event.clientX, event.clientY);
                col.hidden = false;

                if (!elemBelow) return;

                let droppableBelow = elemBelow.closest('.draggable');
                if (currentDroppable != droppableBelow) {
                    if (currentDroppable) { // null when we were not over a droppable before this event
                        leaveDroppable(currentDroppable);
                    }
                    currentDroppable = droppableBelow;
                    if (currentDroppable) { // null if we're not coming over a droppable now
                        // (maybe just left the droppable)
                        enterDroppable(currentDroppable);
                    }
                }
            }

            document.addEventListener('mousemove', onMouseMove);

            col.onmouseup = function () {
                document.removeEventListener('mousemove', onMouseMove);
                col.onmouseup = null;
                col.remove();
            };

            function enterDroppable(elem) {
                elem.classList.add("dropping");
            }

            function leaveDroppable(elem) {
                elem.classList.remove("dropping");
            }
        };
    }
}