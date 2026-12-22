/*
   Licensed to the Apache Software Foundation (ASF) under one or more
   contributor license agreements.  See the NOTICE file distributed with
   this work for additional information regarding copyright ownership.
   The ASF licenses this file to You under the Apache License, Version 2.0
   (the "License"); you may not use this file except in compliance with
   the License.  You may obtain a copy of the License at

       http://www.apache.org/licenses/LICENSE-2.0

   Unless required by applicable law or agreed to in writing, software
   distributed under the License is distributed on an "AS IS" BASIS,
   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
   See the License for the specific language governing permissions and
   limitations under the License.
*/
var showControllersOnly = false;
var seriesFilter = "";
var filtersOnlySampleSeries = true;

/*
 * Add header in statistics table to group metrics by category
 * format
 *
 */
function summaryTableHeader(header) {
    var newRow = header.insertRow(-1);
    newRow.className = "tablesorter-no-sort";
    var cell = document.createElement('th');
    cell.setAttribute("data-sorter", false);
    cell.colSpan = 1;
    cell.innerHTML = "Requests";
    newRow.appendChild(cell);

    cell = document.createElement('th');
    cell.setAttribute("data-sorter", false);
    cell.colSpan = 3;
    cell.innerHTML = "Executions";
    newRow.appendChild(cell);

    cell = document.createElement('th');
    cell.setAttribute("data-sorter", false);
    cell.colSpan = 7;
    cell.innerHTML = "Response Times (ms)";
    newRow.appendChild(cell);

    cell = document.createElement('th');
    cell.setAttribute("data-sorter", false);
    cell.colSpan = 1;
    cell.innerHTML = "Throughput";
    newRow.appendChild(cell);

    cell = document.createElement('th');
    cell.setAttribute("data-sorter", false);
    cell.colSpan = 2;
    cell.innerHTML = "Network (KB/sec)";
    newRow.appendChild(cell);
}

/*
 * Populates the table identified by id parameter with the specified data and
 * format
 *
 */
function createTable(table, info, formatter, defaultSorts, seriesIndex, headerCreator) {
    var tableRef = table[0];

    // Create header and populate it with data.titles array
    var header = tableRef.createTHead();

    // Call callback is available
    if(headerCreator) {
        headerCreator(header);
    }

    var newRow = header.insertRow(-1);
    for (var index = 0; index < info.titles.length; index++) {
        var cell = document.createElement('th');
        cell.innerHTML = info.titles[index];
        newRow.appendChild(cell);
    }

    var tBody;

    // Create overall body if defined
    if(info.overall){
        tBody = document.createElement('tbody');
        tBody.className = "tablesorter-no-sort";
        tableRef.appendChild(tBody);
        var newRow = tBody.insertRow(-1);
        var data = info.overall.data;
        for(var index=0;index < data.length; index++){
            var cell = newRow.insertCell(-1);
            cell.innerHTML = formatter ? formatter(index, data[index]): data[index];
        }
    }

    // Create regular body
    tBody = document.createElement('tbody');
    tableRef.appendChild(tBody);

    var regexp;
    if(seriesFilter) {
        regexp = new RegExp(seriesFilter, 'i');
    }
    // Populate body with data.items array
    for(var index=0; index < info.items.length; index++){
        var item = info.items[index];
        if((!regexp || filtersOnlySampleSeries && !info.supportsControllersDiscrimination || regexp.test(item.data[seriesIndex]))
                &&
                (!showControllersOnly || !info.supportsControllersDiscrimination || item.isController)){
            if(item.data.length > 0) {
                var newRow = tBody.insertRow(-1);
                for(var col=0; col < item.data.length; col++){
                    var cell = newRow.insertCell(-1);
                    cell.innerHTML = formatter ? formatter(col, item.data[col]) : item.data[col];
                }
            }
        }
    }

    // Add support of columns sort
    table.tablesorter({sortList : defaultSorts});
}

$(document).ready(function() {

    // Customize table sorter default options
    $.extend( $.tablesorter.defaults, {
        theme: 'blue',
        cssInfoBlock: "tablesorter-no-sort",
        widthFixed: true,
        widgets: ['zebra']
    });

    var data = {"OkPercent": 100.0, "KoPercent": 0.0};
    var dataset = [
        {
            "label" : "FAIL",
            "data" : data.KoPercent,
            "color" : "#FF6347"
        },
        {
            "label" : "PASS",
            "data" : data.OkPercent,
            "color" : "#9ACD32"
        }];
    $.plot($("#flot-requests-summary"), dataset, {
        series : {
            pie : {
                show : true,
                radius : 1,
                label : {
                    show : true,
                    radius : 3 / 4,
                    formatter : function(label, series) {
                        return '<div style="font-size:8pt;text-align:center;padding:2px;color:white;">'
                            + label
                            + '<br/>'
                            + Math.round10(series.percent, -2)
                            + '%</div>';
                    },
                    background : {
                        opacity : 0.5,
                        color : '#000'
                    }
                }
            }
        },
        legend : {
            show : true
        }
    });

    // Creates APDEX table
    createTable($("#apdexTable"), {"supportsControllersDiscrimination": true, "overall": {"data": [1.0, 500, 1500, "Total"], "isController": false}, "titles": ["Apdex", "T (Toleration threshold)", "F (Frustration threshold)", "Label"], "items": [{"data": [1.0, 500, 1500, "A9 - Add Education"], "isController": false}, {"data": [1.0, 500, 1500, "A5 - Delete Language"], "isController": false}, {"data": [1.0, 500, 1500, "A19 – Search by Category"], "isController": false}, {"data": [1.0, 500, 1500, "A15 - Create Share Skill Listing"], "isController": false}, {"data": [1.0, 500, 1500, "A11 - Add Certification."], "isController": false}, {"data": [1.0, 500, 1500, "Open Mars Home"], "isController": false}, {"data": [1.0, 500, 1500, "A20 - Verify Signed-Out State"], "isController": false}, {"data": [1.0, 500, 1500, "Get Mars Profile Details"], "isController": false}, {"data": [1.0, 500, 1500, "A17b – Re-enable Listing"], "isController": false}, {"data": [1.0, 500, 1500, "Sign in to Mars"], "isController": false}, {"data": [1.0, 500, 1500, "A3 - Add Language"], "isController": false}, {"data": [1.0, 500, 1500, "A16 - View Listing"], "isController": false}, {"data": [1.0, 500, 1500, "A8 - Delete Skill"], "isController": false}, {"data": [1.0, 500, 1500, "A18 – Delete Listing"], "isController": false}, {"data": [1.0, 500, 1500, "A7 - Update Skill"], "isController": false}, {"data": [1.0, 500, 1500, "A4 - Update Language"], "isController": false}, {"data": [1.0, 500, 1500, "A17a – Disable Listing"], "isController": false}, {"data": [1.0, 500, 1500, "A6 - Add Skill"], "isController": false}, {"data": [1.0, 500, 1500, "A13 - Update Description"], "isController": false}, {"data": [1.0, 500, 1500, "A14 - Delete Education"], "isController": false}, {"data": [1.0, 500, 1500, "A12 - Delete Certification"], "isController": false}, {"data": [1.0, 500, 1500, "A10 - Update Education"], "isController": false}]}, function(index, item){
        switch(index){
            case 0:
                item = item.toFixed(3);
                break;
            case 1:
            case 2:
                item = formatDuration(item);
                break;
        }
        return item;
    }, [[0, 0]], 3);

    // Create statistics table
    createTable($("#statisticsTable"), {"supportsControllersDiscrimination": true, "overall": {"data": ["Total", 44, 0, 0.0, 13.977272727272728, 2, 82, 8.0, 30.5, 68.0, 82.0, 38.69832893579595, 27.502645393579595, 20.379837291116974], "isController": false}, "titles": ["Label", "#Samples", "FAIL", "Error %", "Average", "Min", "Max", "Median", "90th pct", "95th pct", "99th pct", "Transactions/s", "Received", "Sent"], "items": [{"data": ["A9 - Add Education", 2, 0, 0.0, 9.5, 3, 16, 9.5, 16.0, 16.0, 16.0, 2.7027027027027026, 0.5463471283783784, 1.7419763513513513], "isController": false}, {"data": ["A5 - Delete Language", 2, 0, 0.0, 9.5, 4, 15, 9.5, 15.0, 15.0, 15.0, 2.577319587628866, 0.4907981636597938, 1.3515826353092784], "isController": false}, {"data": ["A19 – Search by Category", 2, 0, 0.0, 17.5, 17, 18, 17.5, 18.0, 18.0, 18.0, 2.9895366218236172, 21.61867059043348, 1.9939975710014946], "isController": false}, {"data": ["A15 - Create Share Skill Listing", 2, 0, 0.0, 7.0, 6, 8, 7.0, 8.0, 8.0, 8.0, 2.894356005788712, 0.6331403762662808, 2.801080861070912], "isController": false}, {"data": ["A11 - Add Certification.", 2, 0, 0.0, 7.0, 4, 10, 7.0, 10.0, 10.0, 10.0, 2.8011204481792715, 0.5662421218487396, 1.674107142857143], "isController": false}, {"data": ["Open Mars Home", 2, 0, 0.0, 16.0, 5, 27, 16.0, 27.0, 27.0, 27.0, 2.1052631578947367, 4.037828947368421, 0.24876644736842107], "isController": false}, {"data": ["A20 - Verify Signed-Out State", 2, 0, 0.0, 2.0, 2, 2, 2.0, 2.0, 2.0, 2.0, 3.058103975535168, 0.382262996941896, 0.45692373853211005], "isController": false}, {"data": ["Get Mars Profile Details", 2, 0, 0.0, 15.0, 14, 16, 15.0, 16.0, 16.0, 16.0, 2.2650056625141564, 3.701647437712344, 0.9997876557191393], "isController": false}, {"data": ["A17b – Re-enable Listing", 2, 0, 0.0, 5.0, 5, 5, 5.0, 5.0, 5.0, 5.0, 2.9940119760479043, 0.5526057260479041, 1.529168226047904], "isController": false}, {"data": ["Sign in to Mars", 2, 0, 0.0, 70.5, 59, 82, 70.5, 82.0, 82.0, 82.0, 2.059732234809475, 0.9896369721936149, 0.6054486354273945], "isController": false}, {"data": ["A3 - Add Language", 2, 0, 0.0, 37.0, 3, 71, 37.0, 71.0, 71.0, 71.0, 2.2988505747126435, 0.46470905172413796, 1.2100395114942528], "isController": false}, {"data": ["A16 - View Listing", 2, 0, 0.0, 8.5, 4, 13, 8.5, 13.0, 13.0, 13.0, 2.9069767441860463, 2.909815588662791, 1.4222610828488373], "isController": false}, {"data": ["A8 - Delete Skill", 2, 0, 0.0, 6.0, 4, 8, 6.0, 8.0, 8.0, 8.0, 2.6845637583892614, 0.5085989932885906, 1.5939597315436242], "isController": false}, {"data": ["A18 – Delete Listing", 2, 0, 0.0, 12.0, 7, 17, 12.0, 17.0, 17.0, 17.0, 2.9895366218236172, 0.6160080343796711, 1.5443992899850523], "isController": false}, {"data": ["A7 - Update Skill", 2, 0, 0.0, 9.0, 6, 12, 9.0, 12.0, 12.0, 12.0, 2.6525198938992043, 0.5362027519893899, 1.5749336870026525], "isController": false}, {"data": ["A4 - Update Language", 2, 0, 0.0, 20.5, 7, 34, 20.5, 34.0, 34.0, 34.0, 2.4813895781637716, 0.520994882133995, 1.4248604218362282], "isController": false}, {"data": ["A17a – Disable Listing", 2, 0, 0.0, 12.0, 6, 18, 12.0, 18.0, 18.0, 18.0, 2.941176470588235, 0.5457261029411764, 1.5021829044117645], "isController": false}, {"data": ["A6 - Add Skill", 2, 0, 0.0, 9.5, 4, 15, 9.5, 15.0, 15.0, 15.0, 2.617801047120419, 0.5291843913612565, 1.4699566426701571], "isController": false}, {"data": ["A13 - Update Description", 2, 0, 0.0, 10.0, 5, 15, 10.0, 15.0, 15.0, 15.0, 2.857142857142857, 0.6138392857142857, 1.6183035714285716], "isController": false}, {"data": ["A14 - Delete Education", 2, 0, 0.0, 6.5, 4, 9, 6.5, 9.0, 9.0, 9.0, 2.7816411682892905, 0.5921853268428373, 1.4614481919332407], "isController": false}, {"data": ["A12 - Delete Certification", 2, 0, 0.0, 8.0, 4, 12, 8.0, 12.0, 12.0, 12.0, 2.828854314002829, 0.591186350777935, 1.4973037482319662], "isController": false}, {"data": ["A10 - Update Education", 2, 0, 0.0, 9.5, 5, 14, 9.5, 14.0, 14.0, 14.0, 2.743484224965706, 0.5840620713305898, 1.875428669410151], "isController": false}]}, function(index, item){
        switch(index){
            // Errors pct
            case 3:
                item = item.toFixed(2) + '%';
                break;
            // Mean
            case 4:
            // Mean
            case 7:
            // Median
            case 8:
            // Percentile 1
            case 9:
            // Percentile 2
            case 10:
            // Percentile 3
            case 11:
            // Throughput
            case 12:
            // Kbytes/s
            case 13:
            // Sent Kbytes/s
                item = item.toFixed(2);
                break;
        }
        return item;
    }, [[0, 0]], 0, summaryTableHeader);

    // Create error table
    createTable($("#errorsTable"), {"supportsControllersDiscrimination": false, "titles": ["Type of error", "Number of errors", "% in errors", "% in all samples"], "items": []}, function(index, item){
        switch(index){
            case 2:
            case 3:
                item = item.toFixed(2) + '%';
                break;
        }
        return item;
    }, [[1, 1]]);

        // Create top5 errors by sampler
    createTable($("#top5ErrorsBySamplerTable"), {"supportsControllersDiscrimination": false, "overall": {"data": ["Total", 44, 0, "", "", "", "", "", "", "", "", "", ""], "isController": false}, "titles": ["Sample", "#Samples", "#Errors", "Error", "#Errors", "Error", "#Errors", "Error", "#Errors", "Error", "#Errors", "Error", "#Errors"], "items": [{"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}]}, function(index, item){
        return item;
    }, [[0, 0]], 0);

});
