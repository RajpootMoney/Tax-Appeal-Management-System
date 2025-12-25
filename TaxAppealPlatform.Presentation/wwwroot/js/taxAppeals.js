/**
 * Tax Appeals Module
 * 
 * Enterprise jQuery Practices:
 * 1. Namespace Pattern - All code in TaxAppealPlatform namespace to avoid global pollution
 * 2. Module Pattern - Encapsulate functionality in a module
 * 3. Event Delegation - Use $(document).on() for dynamic content
 * 4. Debouncing - Prevent excessive API calls
 * 5. Error Handling - Comprehensive error handling with user feedback
 * 6. Loading States - Visual feedback during operations
 * 7. Cache Busting - Use timestamps for cache invalidation
 * 8. Progressive Enhancement - Works without JavaScript
 */

(function ($, window, document) {
    'use strict';

    // Create namespace if it doesn't exist
    if (typeof window.TaxAppealPlatform === 'undefined') {
        window.TaxAppealPlatform = {};
    }

    /**
     * Tax Appeals Module
     * Handles all tax appeal-related functionality
     */
    var TaxAppeals = {
        // Configuration
        config: {
            debounceDelay: 300, // milliseconds
            cacheBusting: true,
            ajaxTimeout: 30000 // 30 seconds
        },

        // Cache for storing data
        cache: {},

        /**
         * Initialize the module
         * Called when DOM is ready
         */
        init: function () {
            this.bindEvents();
            this.initFilters();
            this.initSearch();
        },

        /**
         * Bind event handlers
         * Uses event delegation for dynamic content
         */
        bindEvents: function () {
            var self = this;

            // Clear filters button
            $(document).on('click', '#clearFilters', function (e) {
                e.preventDefault();
                self.clearFilters();
            });

            // Filter form submission with debouncing
            var debouncedFilter = this.debounce(function () {
                self.submitFilter();
            }, this.config.debounceDelay);

            $(document).on('change', '#statusFilter, #searchTerm', debouncedFilter);

            // AJAX form submission (if enabled)
            $(document).on('submit', '#filterForm', function (e) {
                // Allow normal form submission for progressive enhancement
                // Uncomment below for AJAX submission
                // e.preventDefault();
                // self.submitFilterAjax();
            });
        },

        /**
         * Initialize filter functionality
         */
        initFilters: function () {
            var self = this;

            // Restore filter state from URL parameters
            var urlParams = new URLSearchParams(window.location.search);
            var status = urlParams.get('status');
            if (status) {
                $('#statusFilter').val(status);
            }
        },

        /**
         * Initialize search functionality with debouncing
         */
        initSearch: function () {
            var self = this;

            // Debounced search function
            var debouncedSearch = this.debounce(function () {
                self.performSearch();
            }, this.config.debounceDelay);

            // Bind to search input
            $('#searchTerm').on('input', debouncedSearch);
        },

        /**
         * Submit filter form
         * Normal form submission (progressive enhancement)
         */
        submitFilter: function () {
            var form = $('#filterForm');
            if (form.length) {
                form.submit();
            }
        },

        /**
         * Submit filter form via AJAX
         * Enterprise pattern: AJAX with fallback
         */
        submitFilterAjax: function () {
            var self = this;
            var form = $('#filterForm');
            var formData = form.serialize();
            var url = form.attr('action') || window.location.pathname;

            // Show loading indicator
            this.showLoading();

            // Make AJAX request
            $.ajax({
                url: url,
                type: 'GET',
                data: formData,
                timeout: this.config.ajaxTimeout,
                cache: this.config.cacheBusting ? false : true,
                success: function (response) {
                    self.handleFilterSuccess(response);
                },
                error: function (xhr, status, error) {
                    self.handleAjaxError(xhr, status, error);
                },
                complete: function () {
                    self.hideLoading();
                }
            });
        },

        /**
         * Perform search operation
         * Uses AJAX to search without page reload
         */
        performSearch: function () {
            var self = this;
            var searchTerm = $('#searchTerm').val().trim();
            var status = $('#statusFilter').val();

            // If search is empty, show all results
            if (!searchTerm && !status) {
                this.showAllResults();
                return;
            }

            // Show loading
            this.showLoading();

            // Make AJAX request to search endpoint
            $.ajax({
                url: '/TaxAppeals/Search',
                type: 'GET',
                data: {
                    status: status,
                    search: searchTerm,
                    page: 1,
                    pageSize: 20
                },
                timeout: this.config.ajaxTimeout,
                success: function (data) {
                    self.updateTable(data);
                },
                error: function (xhr, status, error) {
                    self.handleAjaxError(xhr, status, error);
                },
                complete: function () {
                    self.hideLoading();
                }
            });
        },

        /**
         * Update table with new data
         * Enterprise pattern: DOM manipulation optimization
         */
        updateTable: function (data) {
            var $tbody = $('#appealsTableBody');
            var $table = $('#appealsTable');

            // If no data, show message
            if (!data || !data.items || data.items.length === 0) {
                this.showNoResults();
                return;
            }

            // Clear existing rows
            $tbody.empty();

            // Build new rows (using DocumentFragment for performance)
            var fragment = document.createDocumentFragment();
            $.each(data.items, function (index, appeal) {
                var $row = self.buildTableRow(appeal);
                fragment.appendChild($row[0]);
            });

            $tbody.append(fragment);
            $table.show();
            $('#noResultsMessage').hide();
        },

        /**
         * Build table row for an appeal
         * Returns jQuery object
         */
        buildTableRow: function (appeal) {
            var statusClass = this.getStatusBadgeClass(appeal.status);
            var filedDate = appeal.filedDate ? new Date(appeal.filedDate).toLocaleDateString() : 'N/A';
            var estimatedSavings = appeal.estimatedSavings 
                ? '<span class="text-success">$' + appeal.estimatedSavings.toFixed(2) + '</span>'
                : '<span class="text-muted">N/A</span>';

            return $('<tr>')
                .attr('data-appeal-id', appeal.id)
                .html([
                    '<td>' + appeal.id.substring(0, 8) + '...</td>',
                    '<td>' + (appeal.propertyAddress || 'N/A') + '</td>',
                    '<td>' + (appeal.customerName || 'N/A') + '</td>',
                    '<td>' + (appeal.agentName || 'N/A') + '</td>',
                    '<td>' + appeal.taxYear + '</td>',
                    '<td><span class="badge bg-' + statusClass + '">' + appeal.status + '</span></td>',
                    '<td>$' + appeal.originalTaxAmount.toFixed(2) + '</td>',
                    '<td>' + estimatedSavings + '</td>',
                    '<td>' + filedDate + '</td>',
                    '<td><a href="/TaxAppeals/Details/' + appeal.id + '" class="btn btn-sm btn-info"><i class="bi bi-eye"></i> View</a></td>'
                ].join(''));
        },

        /**
         * Get status badge class
         */
        getStatusBadgeClass: function (status) {
            var statusMap = {
                'Draft': 'secondary',
                'Filed': 'primary',
                'UnderReview': 'warning',
                'HearingScheduled': 'info',
                'Closed': 'success',
                'Withdrawn': 'danger'
            };
            return statusMap[status] || 'secondary';
        },

        /**
         * Load documents for an appeal
         * AJAX pattern: Load related data asynchronously
         */
        loadDocuments: function (appealId) {
            var self = this;
            var $container = $('#documentsContainer');

            if (!$container.length || !appealId) {
                return;
            }

            // Show loading
            $container.html('<div class="text-center"><div class="spinner-border text-primary"></div></div>');

            // Make AJAX request (this would call a real endpoint)
            // For now, simulate with timeout
            setTimeout(function () {
                $container.html('<p class="text-muted">No documents found for this appeal.</p>');
            }, 1000);

            // Real implementation would be:
            /*
            $.ajax({
                url: '/TaxAppeals/' + appealId + '/Documents',
                type: 'GET',
                timeout: this.config.ajaxTimeout,
                success: function (data) {
                    self.renderDocuments(data);
                },
                error: function (xhr, status, error) {
                    $container.html('<div class="alert alert-warning">Error loading documents.</div>');
                }
            });
            */
        },

        /**
         * Load agents for dropdown
         * AJAX pattern: Populate dropdowns dynamically
         */
        loadAgents: function () {
            var self = this;
            var $select = $('#AgentId');

            if (!$select.length) {
                return;
            }

            // Make AJAX request to get agents
            $.ajax({
                url: '/Agents/GetActiveAgents',
                type: 'GET',
                timeout: this.config.ajaxTimeout,
                success: function (agents) {
                    // Clear existing options (except first)
                    $select.find('option:not(:first)').remove();

                    // Add agents
                    $.each(agents, function (index, agent) {
                        $select.append($('<option>')
                            .val(agent.id)
                            .text(agent.fullName + ' (' + agent.licenseNumber + ')'));
                    });
                },
                error: function (xhr, status, error) {
                    console.error('Error loading agents:', error);
                    // Fallback: show error message
                    $select.after('<small class="text-danger">Error loading agents. Please refresh the page.</small>');
                }
            });
        },

        /**
         * Submit appeal form via AJAX
         * Enterprise pattern: AJAX form submission with validation
         */
        submitAppealForm: function ($form) {
            var self = this;
            var formData = $form.serialize();
            var url = $form.attr('action');

            // Validate form
            if (!$form.valid()) {
                return false;
            }

            // Show loading
            this.showLoading();
            $('#submitBtn').prop('disabled', true);

            // Make AJAX request
            $.ajax({
                url: url,
                type: 'POST',
                data: formData,
                timeout: this.config.ajaxTimeout,
                success: function (response) {
                    if (response.redirectUrl) {
                        // Redirect on success
                        window.location.href = response.redirectUrl;
                    } else {
                        self.showSuccess('Appeal filed successfully!');
                        // Reset form
                        $form[0].reset();
                    }
                },
                error: function (xhr, status, error) {
                    self.handleFormError(xhr);
                },
                complete: function () {
                    self.hideLoading();
                    $('#submitBtn').prop('disabled', false);
                }
            });

            return false;
        },

        /**
         * Clear all filters
         */
        clearFilters: function () {
            $('#statusFilter').val('');
            $('#searchTerm').val('');
            $('#filterForm').submit();
        },

        /**
         * Show all results (reset search)
         */
        showAllResults: function () {
            // Reload page or reset table
            window.location.href = window.location.pathname;
        },

        /**
         * Show no results message
         */
        showNoResults: function () {
            $('#appealsTable').hide();
            $('#noResultsMessage').show();
        },

        /**
         * Show loading indicator
         */
        showLoading: function () {
            $('#loadingIndicator').show();
            $('#errorMessage').hide();
        },

        /**
         * Hide loading indicator
         */
        hideLoading: function () {
            $('#loadingIndicator').hide();
        },

        /**
         * Handle AJAX success for filters
         */
        handleFilterSuccess: function (response) {
            // Update page content with response
            // This would typically update the table with new data
            console.log('Filter applied successfully');
        },

        /**
         * Handle AJAX errors
         * Enterprise pattern: Comprehensive error handling
         */
        handleAjaxError: function (xhr, status, error) {
            var errorMessage = 'An error occurred while processing your request.';

            // Determine error message based on status
            if (status === 'timeout') {
                errorMessage = 'The request timed out. Please try again.';
            } else if (xhr.status === 404) {
                errorMessage = 'The requested resource was not found.';
            } else if (xhr.status === 500) {
                errorMessage = 'A server error occurred. Please try again later.';
            } else if (xhr.responseJSON && xhr.responseJSON.error) {
                errorMessage = xhr.responseJSON.error.message || errorMessage;
            }

            // Show error message
            $('#errorText').text(errorMessage);
            $('#errorMessage').show();

            // Log error for debugging
            console.error('AJAX Error:', {
                status: xhr.status,
                statusText: xhr.statusText,
                error: error,
                response: xhr.responseText
            });
        },

        /**
         * Handle form submission errors
         */
        handleFormError: function (xhr) {
            var errorMessage = 'An error occurred while filing the appeal.';

            if (xhr.responseJSON) {
                // Display validation errors
                if (xhr.responseJSON.errors) {
                    var errors = xhr.responseJSON.errors;
                    $.each(errors, function (field, messages) {
                        var $field = $('[name="' + field + '"]');
                        var $errorSpan = $field.siblings('.text-danger').first();
                        if (!$errorSpan.length) {
                            $errorSpan = $('<span class="text-danger"></span>');
                            $field.after($errorSpan);
                        }
                        $errorSpan.text(messages.join(', '));
                    });
                    return;
                }

                if (xhr.responseJSON.error) {
                    errorMessage = xhr.responseJSON.error.message || errorMessage;
                }
            }

            $('#errorText').text(errorMessage);
            $('#errorMessage').show();
        },

        /**
         * Show success message
         */
        showSuccess: function (message) {
            $('#successMessage').text(message).show();
            setTimeout(function () {
                $('#successMessage').fadeOut();
            }, 5000);
        },

        /**
         * Debounce function
         * Enterprise pattern: Prevent excessive function calls
         * @param {Function} func - Function to debounce
         * @param {number} wait - Wait time in milliseconds
         * @returns {Function} Debounced function
         */
        debounce: function (func, wait) {
            var timeout;
            return function () {
                var context = this;
                var args = arguments;
                clearTimeout(timeout);
                timeout = setTimeout(function () {
                    func.apply(context, args);
                }, wait);
            };
        }
    };

    // Store reference to self for use in closures
    var self = TaxAppeals;

    // Expose module
    window.TaxAppealPlatform.TaxAppeals = TaxAppeals;

})(jQuery, window, document);


